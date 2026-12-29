"""Tests for codegen/spec_sync.py. No network: every test reads the upstream files with --offline from a temporary directory."""

from __future__ import annotations

import hashlib
import io
import json
import os
import shutil
import subprocess
import sys
import tempfile
import unittest
from contextlib import redirect_stdout
from datetime import datetime, timezone
from pathlib import Path
from typing import Any
from unittest import mock

CODEGEN = Path(__file__).resolve().parent.parent
REPO = CODEGEN.parent
sys.path.insert(0, str(CODEGEN))

import spec_sync  # noqa: E402

NOW = datetime(2026, 10, 17, 6, 17, 30, tzinfo=timezone.utc)
VERIFICATION_URL = "https://docs.didit.me/openapi-25.json"
ACCOUNT_URL = "https://docs.didit.me/openapi-auth.json"
AUTHENTICATION_URL = "https://docs.didit.me/openapi-authentication.json"


def ref(name: str) -> dict[str, str]:
    return {"$ref": f"#/components/schemas/{name}"}


def json_body(schema: dict[str, Any], required: bool = True) -> dict[str, Any]:
    return {"required": required, "content": {"application/json": {"schema": schema}}}


def ok(schema: dict[str, Any]) -> dict[str, Any]:
    return {"200": {"description": "OK", "content": {"application/json": {"schema": schema}}}}


def base_verification() -> dict[str, Any]:
    """A small synthetic verification document."""
    return {
        "openapi": "3.0.0",
        "info": {"title": "Synthetic verification API", "version": "1.0.0"},
        "paths": {
            "/v3/widgets/": {
                "get": {
                    "operationId": "listWidgets",
                    "parameters": [{"name": "limit", "in": "query", "required": False, "schema": {"type": "integer"}}],
                    "responses": ok(ref("WidgetList")),
                },
                "post": {
                    "operationId": "createWidget",
                    "requestBody": json_body(
                        {
                            "type": "object",
                            "required": ["name"],
                            "properties": {"name": {"type": "string"}, "color": {"type": "string"}},
                        }
                    ),
                    "responses": ok(ref("Widget")),
                },
            },
            "/v3/widgets/{widget_id}/": {
                "parameters": [{"name": "widget_id", "in": "path", "required": True, "schema": {"type": "string"}}],
                "get": {"operationId": "getWidget", "responses": ok(ref("Widget"))},
            },
            "/v3/gadgets/{gadget_id}/": {
                "delete": {
                    "operationId": "deleteGadget",
                    "parameters": [{"name": "gadget_id", "in": "path", "required": True, "schema": {"type": "string"}}],
                    "responses": {
                        **ok(ref("Gadget")),
                        "404": {"$ref": "#/components/responses/NotFound"},
                    },
                }
            },
        },
        "components": {
            "schemas": {
                "Widget": {
                    "type": "object",
                    "properties": {
                        "id": {"type": "string"},
                        "name": {"type": "string"},
                        "color": {"type": "string"},
                        "status": {"type": "string", "enum": ["active", "archived"]},
                    },
                },
                "WidgetList": {
                    "type": "object",
                    "properties": {"count": {"type": "integer"}, "results": {"type": "array", "items": ref("Widget")}},
                },
                "Gadget": {"type": "object", "properties": {"id": {"type": "string"}, "part": ref("GadgetPart")}},
                "GadgetPart": {"type": "object", "properties": {"sku": {"type": "string"}}},
                "Error": {"type": "object", "properties": {"detail": {"type": "string"}}},
            },
            "responses": {
                "NotFound": {"description": "Not found", "content": {"application/json": {"schema": ref("Error")}}},
            },
        },
    }


def base_account() -> dict[str, Any]:
    return {
        "openapi": "3.0.0",
        "info": {"title": "Synthetic account API", "version": "1.0.0"},
        "paths": {
            "/login/": {
                "post": {
                    "operationId": "login",
                    "requestBody": json_body({"type": "object", "properties": {"email": {"type": "string"}}}),
                    "responses": ok({"type": "object", "properties": {"access_token": {"type": "string"}}}),
                }
            }
        },
        "components": {"schemas": {}},
    }


def base_authentication() -> dict[str, Any]:
    """A small synthetic Authentication document: its naming is upstream, there is no overlay for it."""
    return {
        "openapi": "3.0.3",
        "info": {"title": "Synthetic authentication API", "version": "1.0.0"},
        "paths": {
            "/session/": {
                "get": {
                    "operationId": "getSession",
                    "x-didit-sdk": {"resource": "authentication", "method": "get_session", "auth": "access_token", "server": True},
                    "responses": ok({"type": "object", "properties": {"sid": {"type": "string"}}}),
                },
                "delete": {
                    "operationId": "revokeSession",
                    "x-didit-sdk": {"resource": "authentication", "method": "revoke_session", "auth": "access_token", "server": True},
                    "responses": {"204": {"description": "Revoked"}},
                },
            }
        },
        "components": {"schemas": {}},
    }


def base_overlay() -> dict[str, Any]:
    return {
        "description": "Synthetic overlay.",
        "version": 1,
        "operations": {
            "DELETE /v3/gadgets/{gadget_id}/": {"auth": "api_key", "method": "delete", "resource": "gadgets", "server": True},
            "GET /v3/widgets/": {"auth": "api_key", "method": "list", "resource": "widgets", "server": True},
            "GET /v3/widgets/{widget_id}/": {"auth": "api_key", "method": "retrieve", "resource": "widgets", "server": True},
            "POST /v3/widgets/": {"auth": "api_key", "method": "create", "resource": "widgets", "server": True},
            "account POST /login/": {"resource": "account", "method": "login", "auth": "none", "server": True},
        },
    }


def encode(document: dict[str, Any]) -> bytes:
    return (json.dumps(document, indent=2) + "\n").encode("utf-8")


class SpecSyncTest(unittest.TestCase):
    def setUp(self) -> None:
        self.tmp = Path(tempfile.mkdtemp(prefix="spec-sync-test-"))
        self.addCleanup(shutil.rmtree, self.tmp, ignore_errors=True)
        self.root = self.tmp / "repo"
        self.openapi = self.root / "openapi"
        self.offline = self.tmp / "upstream"
        self.openapi.mkdir(parents=True)
        self.offline.mkdir()
        self.github_output = self.tmp / "github_output"
        self.github_output.write_text("", "utf-8")
        environment = {key: value for key, value in os.environ.items() if key not in ("GITHUB_OUTPUT", "GITHUB_STEP_SUMMARY")}
        environment["GITHUB_OUTPUT"] = str(self.github_output)
        patcher = mock.patch.dict(os.environ, environment, clear=True)
        patcher.start()
        self.addCleanup(patcher.stop)

        verification, account, authentication = encode(base_verification()), encode(base_account()), encode(base_authentication())
        (self.openapi / "verification.json").write_bytes(verification)
        (self.openapi / "account.json").write_bytes(account)
        (self.openapi / "authentication.json").write_bytes(authentication)
        self.source = {
            "verification.json": {"url": VERIFICATION_URL, "sha256": hashlib.sha256(verification).hexdigest(), "fetched_at": "2026-10-16T06:17:00Z"},
            "account.json": {"url": ACCOUNT_URL, "sha256": hashlib.sha256(account).hexdigest(), "fetched_at": "2026-10-16T06:17:00Z"},
            "authentication.json": {"url": AUTHENTICATION_URL, "sha256": hashlib.sha256(authentication).hexdigest(), "fetched_at": "2026-10-16T06:17:00Z"},
            "webhook-vectors.json": {"generator": "synthetic", "source": "synthetic"},
        }
        (self.openapi / "SOURCE.json").write_text(json.dumps(self.source, indent=1), "utf-8")
        (self.openapi / "overlay.json").write_text(json.dumps(base_overlay(), indent=1), "utf-8")
        self.publish(base_verification(), base_account())

    # helpers

    def publish(self, verification: dict[str, Any], account: dict[str, Any] | None = None, authentication: dict[str, Any] | None = None) -> bytes:
        raw = encode(verification)
        (self.offline / "verification.json").write_bytes(raw)
        (self.offline / "account.json").write_bytes(encode(account or base_account()))
        (self.offline / "authentication.json").write_bytes(encode(authentication or base_authentication()))
        return raw

    def install(self, verification: dict[str, Any]) -> None:
        """Makes `verification` the committed document the next sync starts from."""
        raw = encode(verification)
        (self.openapi / "verification.json").write_bytes(raw)
        self.source["verification.json"]["sha256"] = hashlib.sha256(raw).hexdigest()
        (self.openapi / "SOURCE.json").write_text(json.dumps(self.source, indent=1), "utf-8")

    def sync(self, write: bool = True) -> tuple[spec_sync.Report, str]:
        summary = self.tmp / "summary.md"
        self.message = self.tmp / "commit-message.txt"
        with redirect_stdout(io.StringIO()):
            report = spec_sync.run(self.root, offline=self.offline, write=write, summary_path=summary, now=NOW, commit_message_path=self.message)
        return report, summary.read_text("utf-8")

    def commit_message(self) -> str:
        return self.message.read_text("utf-8")

    def snapshot(self) -> dict[str, bytes]:
        return {path.name: path.read_bytes() for path in sorted(self.openapi.iterdir())}

    def overlay_ops(self) -> dict[str, Any]:
        return json.loads((self.openapi / "overlay.json").read_text("utf-8"))["operations"]

    def outputs(self) -> dict[str, str]:
        lines = self.github_output.read_text("utf-8").splitlines()
        return dict(line.split("=", 1) for line in lines if "=" in line)

    @staticmethod
    def section(summary: str, title: str) -> str:
        start = summary.index(f"### {title}\n")
        end = summary.find("\n### ", start + 1)
        return summary[start : end if end != -1 else len(summary)]

    @staticmethod
    def changes(report: spec_sync.Report) -> list[tuple[str, str, str, str, str]]:
        return [(c.operation, c.location, c.field, c.kind, c.detail) for c in report.breaking]

    # tests

    def test_no_change_writes_nothing(self) -> None:
        before = self.snapshot()
        report, summary = self.sync()
        self.assertFalse(report.changed)
        self.assertEqual(before, self.snapshot())
        self.assertIn("No upstream changes.", summary)
        self.assertNotIn("Breaking changes", summary)
        self.assertEqual(self.outputs(), {"changed": "false", "needs_naming": "false", "type": "chore", "date": "2026-10-17"})

    def test_added_operations(self) -> None:
        verification = base_verification()
        verification["paths"]["/v3/gizmos/"] = {"post": {"operationId": "createGizmo", "summary": "Create a gizmo", "responses": ok({"type": "object"})}}
        verification["paths"]["/v3/sprockets/"] = {
            "get": {
                "operationId": "listSprockets",
                "x-didit-sdk": {"resource": "sprockets", "method": "list", "auth": "api_key", "server": True},
                "responses": ok(ref("Sprocket")),
            }
        }
        verification["components"]["schemas"]["Sprocket"] = {"type": "object", "properties": {"id": {"type": "string"}}}
        overlay_before = (self.openapi / "overlay.json").read_bytes()
        account_before = (self.openapi / "account.json").read_bytes()
        published = self.publish(verification)

        report, summary = self.sync()

        self.assertTrue(report.changed)
        self.assertEqual(published, (self.openapi / "verification.json").read_bytes(), "upstream bytes are copied as downloaded")
        self.assertEqual(account_before, (self.openapi / "account.json").read_bytes())
        self.assertEqual(overlay_before, (self.openapi / "overlay.json").read_bytes(), "an unchanged overlay is not rewritten")
        source = json.loads((self.openapi / "SOURCE.json").read_text("utf-8"))
        self.assertEqual(source["verification.json"]["sha256"], hashlib.sha256(published).hexdigest())
        self.assertEqual(source["verification.json"]["fetched_at"], "2026-10-17T06:17:30Z")
        self.assertEqual(source["verification.json"]["url"], VERIFICATION_URL)
        self.assertEqual(source["account.json"], self.source["account.json"])
        self.assertEqual(source["webhook-vectors.json"], self.source["webhook-vectors.json"])

        added = self.section(summary, "Operations")
        self.assertIn("`POST /v3/gizmos/`: no SDK naming", added)
        self.assertIn("`GET /v3/sprockets/`: sprockets.list", added)
        self.assertIn("`createGizmo`", self.section(summary, "Needs SDK naming"))
        self.assertIn("`Sprocket` (verification)", self.section(summary, "Schemas"))
        self.assertTrue(summary.startswith("### Breaking changes\n"), "the pull request body opens with the breaking changes")
        self.assertIn("None detected.", self.section(summary, "Breaking changes"))
        self.assertIn("`feat(spec)`", self.section(summary, "Release"))
        self.assertEqual(self.commit_message(), "feat(spec): sync API spec 2026-10-17\n")
        self.assertEqual(self.outputs(), {"changed": "true", "needs_naming": "true", "type": "feat", "date": "2026-10-17"})

    def test_removed_operation_is_deprecated(self) -> None:
        verification = base_verification()
        del verification["paths"]["/v3/gadgets/{gadget_id}/"]
        self.publish(verification)

        report, summary = self.sync()

        self.assertEqual(report.removed, [("DELETE /v3/gadgets/{gadget_id}/", "gadgets.delete")])
        deprecated = json.loads((self.openapi / "deprecated-operations.json").read_text("utf-8"))
        self.assertEqual(set(deprecated), {"description", "operations", "schemas"})
        record = deprecated["operations"]["DELETE /v3/gadgets/{gadget_id}/"]
        self.assertEqual(record["removed_on"], "2026-10-17")
        self.assertEqual(record["naming"], base_overlay()["operations"]["DELETE /v3/gadgets/{gadget_id}/"])
        self.assertEqual(record["path"], "/v3/gadgets/{gadget_id}/")
        self.assertEqual(record["method"], "delete")
        self.assertEqual(record["operation"]["operationId"], "deleteGadget")
        self.assertNotIn("$ref", record["operation"]["responses"]["404"], "non-schema $refs are inlined")
        self.assertEqual(record["operation"]["responses"]["404"]["description"], "Not found")
        self.assertEqual(sorted(deprecated["schemas"]["verification"]), ["Error", "Gadget", "GadgetPart"], "schemas are copied transitively")
        self.assertEqual(deprecated["schemas"]["account"], {})
        self.assertNotIn("DELETE /v3/gadgets/{gadget_id}/", self.overlay_ops(), "the naming moves to deprecated-operations.json")

        self.assertEqual(self.changes(report), [("DELETE /v3/gadgets/{gadget_id}/", "operation", "", "removed", "")])
        self.assertIn("- `DELETE /v3/gadgets/{gadget_id}/`: operation removed", self.section(summary, "Breaking changes"))
        deprecated_section = self.section(summary, "Deprecated SDK methods")
        self.assertIn("`[Obsolete]`, until the next minor release", deprecated_section)
        self.assertIn("`DELETE /v3/gadgets/{gadget_id}/`: gadgets.delete", deprecated_section)

    def test_deprecated_operation_restored_when_it_returns(self) -> None:
        verification = base_verification()
        del verification["paths"]["/v3/gadgets/{gadget_id}/"]
        self.publish(verification)
        self.sync()
        self.assertTrue((self.openapi / "deprecated-operations.json").exists())

        self.publish(base_verification())
        _, summary = self.sync()

        self.assertFalse((self.openapi / "deprecated-operations.json").exists())
        self.assertEqual(self.overlay_ops()["DELETE /v3/gadgets/{gadget_id}/"], base_overlay()["operations"]["DELETE /v3/gadgets/{gadget_id}/"])
        self.assertIn("back upstream", self.section(summary, "Overlay"))

    def test_overlay_entry_dropped_when_upstream_carries_identical_naming(self) -> None:
        verification = base_verification()
        verification["paths"]["/v3/widgets/"]["get"]["x-didit-sdk"] = dict(base_overlay()["operations"]["GET /v3/widgets/"])
        self.publish(verification)

        report, summary = self.sync()

        expected = base_overlay()
        del expected["operations"]["GET /v3/widgets/"]
        self.assertEqual((self.openapi / "overlay.json").read_text("utf-8"), json.dumps(expected, indent=1), "1-space indent, sorted keys, entries keep their key order")
        self.assertIn("Deleted `GET /v3/widgets/`: upstream now carries the same `x-didit-sdk`.", self.section(summary, "Overlay"))
        self.assertIn("None detected.", self.section(summary, "Breaking changes"))
        self.assertEqual(report.commit_type, "chore", "upstream adopting the overlay naming as it is changes nothing a caller sees")

    def test_upstream_naming_wins_over_a_different_overlay_entry(self) -> None:
        verification = base_verification()
        verification["paths"]["/v3/widgets/"]["get"]["x-didit-sdk"] = {"resource": "widgets", "method": "list_all", "auth": "api_key", "server": True}
        self.publish(verification)

        report, summary = self.sync()

        self.assertNotIn("GET /v3/widgets/", self.overlay_ops())
        self.assertIn(("GET /v3/widgets/", "widgets.list_all"), report.changed_ops)
        self.assertIn("Naming change `GET /v3/widgets/`: overlay `widgets.list`, upstream `widgets.list_all`", self.section(summary, "Overlay"))
        self.assertIn("SDK naming of `GET /v3/widgets/` changes from `widgets.list` to `widgets.list_all`", self.section(summary, "SDK naming changes"))
        self.assertEqual(report.breaking, [], "a new SDK name for the same endpoint is not an API change")
        self.assertEqual(report.commit_type, "feat")

    def test_renamed_operation_keeps_an_obsolete_alias(self) -> None:
        verification = base_verification()
        verification["paths"]["/v3/widgets/"]["get"]["x-didit-sdk"] = {"resource": "widgets", "method": "list_all", "auth": "api_key", "server": True}
        self.publish(verification)

        report, summary = self.sync()

        deprecated = json.loads((self.openapi / "deprecated-operations.json").read_text("utf-8"))
        record = deprecated["operations"]["GET /v3/widgets/ (renamed from widgets.list)"]
        self.assertEqual(record["naming"], {"resource": "widgets", "method": "list", "auth": "api_key", "server": True})
        self.assertEqual(record["renamed_to"]["method"], "list_all")
        self.assertEqual((record["path"], record["method"], record["removed_on"]), ("/v3/widgets/", "get", "2026-10-17"))
        self.assertNotIn("operation", record, "the alias calls the live operation")
        self.assertIn(("GET /v3/widgets/ (renamed from widgets.list)", "widgets.list"), report.deprecated)
        self.assertIn("the old method stays as an `[Obsolete]` alias", self.section(summary, "SDK naming changes"))
        self.assertIn("renamed from widgets.list", self.section(summary, "Deprecated SDK methods"))

        # Renamed back: the first alias is no longer needed, the name it replaced gets one.
        verification = base_verification()
        verification["paths"]["/v3/widgets/"]["get"]["x-didit-sdk"] = dict(base_overlay()["operations"]["GET /v3/widgets/"])
        self.publish(verification)
        _, summary = self.sync()
        deprecated = json.loads((self.openapi / "deprecated-operations.json").read_text("utf-8"))
        self.assertNotIn("GET /v3/widgets/ (renamed from widgets.list)", deprecated["operations"])
        self.assertIn("GET /v3/widgets/ (renamed from widgets.list_all)", deprecated["operations"])

    def test_moved_operation_keeps_its_method_on_the_new_path(self) -> None:
        verification = base_verification()
        moved = verification["paths"].pop("/v3/gadgets/{gadget_id}/")
        moved["delete"]["x-didit-sdk"] = dict(base_overlay()["operations"]["DELETE /v3/gadgets/{gadget_id}/"])
        verification["paths"]["/v3/parts/{gadget_id}/"] = moved
        self.publish(verification)

        report, summary = self.sync()

        self.assertEqual(report.moved, [("DELETE /v3/gadgets/{gadget_id}/", "DELETE /v3/parts/{gadget_id}/", "gadgets.delete")])
        self.assertEqual(report.deprecated, [])
        self.assertFalse((self.openapi / "deprecated-operations.json").exists())
        self.assertNotIn("DELETE /v3/gadgets/{gadget_id}/", self.overlay_ops())
        self.assertIn("`DELETE /v3/gadgets/{gadget_id}/` to `DELETE /v3/parts/{gadget_id}/`: gadgets.delete", self.section(summary, "Operations"))
        self.assertEqual(self.changes(report), [], "the method stays and calls the new path with the same request and response")

    def test_moved_operation_changes_count_under_its_new_path(self) -> None:
        verification = base_verification()
        moved = verification["paths"].pop("/v3/gadgets/{gadget_id}/")
        moved["delete"]["x-didit-sdk"] = dict(base_overlay()["operations"]["DELETE /v3/gadgets/{gadget_id}/"])
        moved["delete"]["parameters"][0]["schema"] = {"type": "integer"}
        verification["paths"]["/v3/parts/{gadget_id}/"] = moved
        self.publish(verification)

        report, _ = self.sync()

        self.assertEqual(report.moved, [("DELETE /v3/gadgets/{gadget_id}/", "DELETE /v3/parts/{gadget_id}/", "gadgets.delete")])
        self.assertEqual(self.changes(report), [("DELETE /v3/parts/{gadget_id}/", "path parameter", "gadget_id", "type", "string->integer")])

    def test_operations_not_on_the_server_sdks_are_listed_never_counted(self) -> None:
        overlay = base_overlay()
        overlay["operations"]["GET /v3/widgets/"]["server"] = False
        (self.openapi / "overlay.json").write_text(json.dumps(overlay, indent=1), "utf-8")
        verification = base_verification()
        del verification["paths"]["/v3/widgets/"]["get"]["parameters"]
        verification["components"]["schemas"]["Gadget"]["properties"]["id"] = {"type": "integer"}
        verification["paths"]["/v3/gadgets/{gadget_id}/"]["delete"]["x-didit-sdk"] = {"resource": "gadgets", "method": "delete", "auth": "device_token", "server": False}  # fmt: skip
        self.publish(verification)

        report, _ = self.sync()

        # GET /v3/widgets/ has server: false; DELETE /v3/gadgets/{gadget_id}/ leaves the server SDKs, so its method goes.
        self.assertEqual(self.changes(report), [("DELETE /v3/gadgets/{gadget_id}/", "operation", "", "removed", "")])
        self.assertEqual(report.commit_type, "feat")

    def test_breaking_section(self) -> None:
        verification = base_verification()
        schemas = verification["components"]["schemas"]
        del schemas["Widget"]["properties"]["color"]
        del schemas["GadgetPart"]
        schemas["Gadget"]["properties"]["part"] = {"type": "string"}
        verification["paths"]["/v3/widgets/"]["get"]["parameters"][0]["required"] = True
        create = verification["paths"]["/v3/widgets/"]["post"]
        create["requestBody"]["content"]["application/json"]["schema"]["required"] = ["name", "color"]
        verification["paths"]["/v3/widgets/{widget_id}/"]["get"]["parameters"] = [{"name": "expand", "in": "query", "required": True, "schema": {"type": "string"}}]
        self.publish(verification)

        report, summary = self.sync()

        self.assertEqual(
            self.changes(report),
            [
                ("DELETE /v3/gadgets/{gadget_id}/", "response", "part", "type", "object->string"),
                ("GET /v3/widgets/", "query parameter", "limit", "now-required", ""),
                ("GET /v3/widgets/", "response", "results[].color", "removed", ""),
                ("GET /v3/widgets/{widget_id}/", "query parameter", "expand", "now-required", ""),
                ("GET /v3/widgets/{widget_id}/", "response", "color", "removed", ""),
                ("POST /v3/widgets/", "request", "color", "now-required", ""),
                ("POST /v3/widgets/", "response", "color", "removed", ""),
            ],
        )
        breaking = self.section(summary, "Breaking changes")
        self.assertIn("- `DELETE /v3/gadgets/{gadget_id}/` response `part`: type changed from object to string", breaking)
        self.assertIn("- `GET /v3/widgets/` query parameter `limit`: now required", breaking)
        self.assertIn("- `GET /v3/widgets/` response `results[].color`: removed", breaking)
        self.assertIn("- `POST /v3/widgets/` request `color`: now required", breaking)
        self.assertNotIn("parameter `widget_id`", breaking, "an unchanged path-level parameter is not newly required")
        self.assertIn("`Widget` (verification)", self.section(summary, "Schemas"))
        self.assertEqual(sorted(key for key, _ in report.changed_ops), ["GET /v3/widgets/", "GET /v3/widgets/{widget_id}/", "POST /v3/widgets/"])

    def test_type_null_and_enum_changes_through_refs_and_arrays(self) -> None:
        verification = base_verification()
        schemas = verification["components"]["schemas"]
        widget = schemas["Widget"]["properties"]
        widget["name"] = {"type": "integer"}
        widget["color"] = {"type": "string", "nullable": True}  # OpenAPI 3.0
        widget["status"] = {"type": "string", "enum": ["active"]}
        schemas["GadgetPart"]["properties"]["sku"] = {"type": ["string", "null"]}  # OpenAPI 3.1
        schemas["WidgetList"]["properties"]["count"] = {"anyOf": [{"type": "integer"}, {"type": "null"}]}
        verification["paths"]["/v3/widgets/"]["get"]["parameters"][0]["schema"] = {"type": "string"}
        del verification["paths"]["/v3/widgets/"]["post"]["requestBody"]["content"]["application/json"]["schema"]["properties"]["color"]
        self.publish(verification)

        report, summary = self.sync()

        expected = [("DELETE /v3/gadgets/{gadget_id}/", "response", "part.sku", "now-null", ""), ("GET /v3/widgets/", "query parameter", "limit", "type", "integer->string")]
        for key, prefix in (("GET /v3/widgets/", "results[]."), ("GET /v3/widgets/{widget_id}/", ""), ("POST /v3/widgets/", "")):
            if key == "GET /v3/widgets/":
                expected.append((key, "response", "count", "now-null", ""))
            if key == "POST /v3/widgets/":
                expected.append((key, "request", "color", "removed", ""))
            expected += [
                (key, "response", f"{prefix}color", "now-null", ""),
                (key, "response", f"{prefix}name", "type", "string->integer"),
                (key, "response", f"{prefix}status", "enum-value-removed", '"archived"'),
            ]
        self.assertEqual(self.changes(report), expected)
        breaking = self.section(summary, "Breaking changes")
        self.assertIn("- `GET /v3/widgets/{widget_id}/` response `status`: enum value `\"archived\"` removed", breaking)
        self.assertIn("- `GET /v3/widgets/` response `count`: can now be null", breaking)
        self.assertEqual(report.commit_type, "feat")

    def test_every_success_response_is_compared(self) -> None:
        verification = base_verification()
        responses = verification["paths"]["/v3/widgets/"]["post"]["responses"]
        responses["201"] = {"description": "Created", "content": {"application/json": {"schema": ref("Widget")}}}
        responses["202"] = {"description": "Accepted", "content": {"application/json": {"schema": {"type": "object", "properties": {"request_id": {"type": "string"}}}}}}
        self.install(verification)
        del verification["components"]["schemas"]["Widget"]["properties"]["color"]  # in 200 and 201: reported once
        responses["202"]["content"]["application/json"]["schema"]["properties"]["request_id"] = {"type": "integer"}
        gadget = verification["paths"]["/v3/gadgets/{gadget_id}/"]["delete"]["responses"]
        gadget["202"] = gadget.pop("200")  # the only success status changed: its body is still compared
        verification["components"]["schemas"]["GadgetPart"]["properties"]["sku"] = {"type": "integer"}
        self.publish(verification)

        report, _ = self.sync()

        self.assertEqual(
            self.changes(report),
            [
                ("DELETE /v3/gadgets/{gadget_id}/", "response", "part.sku", "type", "string->integer"),
                ("GET /v3/widgets/", "response", "results[].color", "removed", ""),
                ("GET /v3/widgets/{widget_id}/", "response", "color", "removed", ""),
                ("POST /v3/widgets/", "response", "color", "removed", ""),
                ("POST /v3/widgets/", "response", "request_id", "type", "string->integer"),
            ],
        )

    def test_body_whose_media_type_changed_or_that_was_removed(self) -> None:
        verification = base_verification()
        paths = verification["paths"]
        paths["/v3/widgets/{widget_id}/"]["get"]["responses"] = {"200": {"description": "PDF", "content": {"application/pdf": {"schema": {"type": "string", "format": "binary"}}}}}
        paths["/v3/gadgets/{gadget_id}/"]["delete"]["responses"]["204"] = {"description": "Deleted"}
        del paths["/v3/gadgets/{gadget_id}/"]["delete"]["responses"]["200"]
        del paths["/v3/widgets/"]["post"]["requestBody"]
        # A media type added next to JSON changes nothing typed code reads.
        paths["/v3/widgets/"]["get"]["responses"]["200"]["content"]["text/csv"] = {"schema": {"type": "string"}}
        self.publish(verification)

        report, summary = self.sync()

        # The only 2xx body replaced by none: the method returns null where it returned an object (DESIGN.md 3.1).
        self.assertEqual(
            self.changes(report),
            [
                ("DELETE /v3/gadgets/{gadget_id}/", "response", "", "now-null", ""),
                ("DELETE /v3/gadgets/{gadget_id}/", "response", "", "type", "object->null"),
                ("GET /v3/widgets/{widget_id}/", "response", "", "type", "object->string (binary)"),
                ("POST /v3/widgets/", "request", "color", "removed", ""),
                ("POST /v3/widgets/", "request", "name", "removed", ""),
            ],
        )
        breaking = self.section(summary, "Breaking changes")
        self.assertIn("- `GET /v3/widgets/{widget_id}/` response body: type changed from object to string (binary)", breaking)
        self.assertIn("- `DELETE /v3/gadgets/{gadget_id}/` response body: can now be null", breaking)
        self.assertIn("- `POST /v3/widgets/` request `name`: removed", breaking)

    def test_union_and_format_changes_that_change_the_generated_type(self) -> None:
        verification = base_verification()
        schemas = verification["components"]["schemas"]
        widget = schemas["Widget"]["properties"]
        widget["size"] = {"oneOf": [{"type": "integer"}, {"type": "string"}]}
        self.install(verification)
        widget["name"] = {"oneOf": [{"type": "integer"}, {"type": "boolean"}]}  # a string becomes a union
        widget["size"]["oneOf"].append({"type": "boolean"})  # a union gains a variant
        widget["id"] = {"type": "string", "format": "date-time"}  # a string becomes a date and time
        widget["color"] = {"type": "string", "format": "uri"}  # a format no SDK maps to a type of its own
        # An added object variant is listed and the variant GadgetPart became is still compared (DESIGN.md 3.1); one
        # variant and null is the same type, now nullable.
        schemas["Gadget"]["properties"]["part"] = {"oneOf": [ref("GadgetPart"), {"type": "object", "properties": {"serial": {"type": "string"}}}]}
        schemas["GadgetPart"]["properties"]["sku"] = {"oneOf": [{"type": "string"}, {"type": "null"}]}
        create = verification["paths"]["/v3/widgets/"]["post"]["requestBody"]["content"]["application/json"]["schema"]
        create["properties"]["color"] = {"type": "string", "format": "binary"}
        self.publish(verification)

        report, summary = self.sync()

        expected = [("DELETE /v3/gadgets/{gadget_id}/", "response", "part(oneOf 1).sku", "now-null", "")]
        for key, prefix in (("GET /v3/widgets/", "results[]."), ("GET /v3/widgets/{widget_id}/", ""), ("POST /v3/widgets/", "")):
            if key == "POST /v3/widgets/":
                expected.append((key, "request", "color", "type", "string->string (binary)"))
            expected += [
                (key, "response", f"{prefix}id", "type", "string->string (date-time)"),
                (key, "response", f"{prefix}name", "type", "string->boolean|integer"),
                (key, "response", f"{prefix}size", "type", "integer|string->boolean|integer|string"),
            ]
        self.assertEqual(self.changes(report), expected)
        breaking = self.section(summary, "Breaking changes")
        self.assertIn("- `GET /v3/widgets/{widget_id}/` response `name`: type changed from string to boolean|integer", breaking)
        self.assertIn("- `GET /v3/widgets/{widget_id}/` response `id`: type changed from string to string (date-time)", breaking)
        self.assertIn("- `DELETE /v3/gadgets/{gadget_id}/` response `part(oneOf 1).sku`: can now be null", breaking)

    def test_fields_declared_beside_union_variants(self) -> None:
        verification = base_verification()
        gadget = verification["components"]["schemas"]["Gadget"]["properties"]
        serial = {"type": "object", "properties": {"serial": {"type": "string"}}}
        gadget["part"] = {"properties": {"vendor": {"type": "string"}}, "oneOf": [ref("GadgetPart"), serial]}
        gadget["owner"] = {"type": "object", "properties": {"id": {"type": "string"}, "name": {"type": "string"}}}
        gadget["label"] = {"properties": {"lang": {"type": "string"}}, "anyOf": [{"type": "object", "properties": {"text": {"type": "string"}}}, {"type": "null"}]}
        create = verification["paths"]["/v3/widgets/"]["post"]["requestBody"]["content"]["application/json"]
        create["schema"] = {"oneOf": [create["schema"], serial]}
        self.install(verification)
        del gadget["part"]["properties"]  # the last field beside the variants
        # The same fields, now split between the union and its variants: nothing typed code reads changed.
        gadget["owner"] = {
            "properties": {"id": {"type": "string"}},
            "oneOf": [{"type": "object", "properties": {"name": {"type": "string"}}}, {"type": "object", "properties": {"team": {"type": "string"}}}],
        }
        del gadget["label"]["anyOf"][0]["properties"]["text"]  # one variant and null keeps its own fields and the union's
        create["schema"].update({"properties": {"vendor": {"type": "string"}}, "required": ["vendor"]})  # the first one
        self.publish(verification)

        report, _ = self.sync()

        self.assertEqual(
            self.changes(report),
            [
                ("DELETE /v3/gadgets/{gadget_id}/", "response", "label.text", "removed", ""),
                ("DELETE /v3/gadgets/{gadget_id}/", "response", "part.vendor", "removed", ""),
                ("POST /v3/widgets/", "request", "vendor", "now-required", ""),
            ],
        )

    def test_unconstrained_type_enum_inside_all_of_and_renamed_component(self) -> None:
        verification = base_verification()
        schemas = verification["components"]["schemas"]
        schemas["WidgetStatus"] = {"type": "string", "enum": ["active", "archived"]}
        schemas["Widget"]["properties"]["status"] = {"allOf": [ref("WidgetStatus")], "default": "active"}  # as drf-spectacular wraps a $ref
        self.install(verification)
        schemas["WidgetStatus"]["enum"] = ["active"]
        schemas["Widget"]["properties"]["color"] = {}  # a string becomes any JSON value
        # Renamed, every reference follows: the SDK type is renamed too, which the DESIGN.md 3.1 list does not count.
        schemas["GadgetPartV2"] = schemas.pop("GadgetPart")
        schemas["Gadget"]["properties"]["part"] = ref("GadgetPartV2")
        self.publish(verification)

        report, summary = self.sync()

        expected = []
        for key, prefix in (("GET /v3/widgets/", "results[]."), ("GET /v3/widgets/{widget_id}/", ""), ("POST /v3/widgets/", "")):
            expected += [
                (key, "response", f"{prefix}color", "type", "string->any"),
                (key, "response", f"{prefix}status", "enum-value-removed", '"archived"'),
            ]
        self.assertEqual(self.changes(report), expected)
        breaking = self.section(summary, "Breaking changes")
        self.assertIn("- `GET /v3/widgets/{widget_id}/` response `color`: type changed from string to any", breaking)
        self.assertEqual(report.commit_type, "feat")

    def test_property_named_like_a_documentation_key_is_compared(self) -> None:
        verification = base_verification()
        verification["components"]["schemas"]["GadgetPart"]["properties"]["description"] = {"type": "string"}
        self.install(verification)
        del verification["components"]["schemas"]["GadgetPart"]["properties"]["description"]
        self.publish(verification)

        report, _ = self.sync()

        self.assertEqual(self.changes(report), [("DELETE /v3/gadgets/{gadget_id}/", "response", "part.description", "removed", "")])
        self.assertEqual(report.commit_type, "feat")

    def test_documentation_only_change_is_chore(self) -> None:
        verification = base_verification()
        verification["info"]["version"] = "1.0.1"
        widgets = verification["paths"]["/v3/widgets/"]
        widgets["get"]["summary"] = "List widgets"
        widgets["get"]["description"] = "Every widget of the application."
        widgets["get"]["tags"] = ["Widgets"]
        widgets["get"]["x-codeSamples"] = [{"lang": "csharp", "source": "await client.Widgets.ListAsync();"}]
        widgets["get"]["parameters"][0]["description"] = "Page size."
        widgets["get"]["parameters"][0]["example"] = 10
        widgets["post"]["requestBody"]["content"]["application/json"]["examples"] = {"basic": {"value": {"name": "Gizmo"}}}
        verification["components"]["schemas"]["Widget"]["properties"]["name"]["title"] = "Name"
        verification["components"]["schemas"]["Widget"]["properties"]["name"]["example"] = "Gizmo"
        self.publish(verification)

        report, summary = self.sync()

        self.assertTrue(report.changed)
        self.assertEqual(report.commit_type, "chore")
        self.assertEqual(report.breaking, [])
        self.assertIn("None detected.", self.section(summary, "Breaking changes"))
        self.assertIn("`chore(spec)`: only descriptions, examples or other documentation changed", self.section(summary, "Release"))
        self.assertEqual(self.commit_message(), "chore(spec): sync API spec 2026-10-17\n")
        self.assertEqual(self.outputs()["type"], "chore")

    def test_observable_change_without_breaking_change_is_feat(self) -> None:
        verification = base_verification()
        verification["components"]["schemas"]["Widget"]["properties"]["size"] = {"type": "integer"}
        verification["components"]["schemas"]["Widget"]["properties"]["status"]["enum"].append("deleted")
        self.publish(verification)

        report, summary = self.sync()

        self.assertEqual(report.commit_type, "feat")
        self.assertIn("None detected.", self.section(summary, "Breaking changes"))
        self.assertEqual(self.commit_message(), "feat(spec): sync API spec 2026-10-17\n")

    def test_commit_message_lists_each_breaking_change_for_the_release_notes(self) -> None:
        verification = base_verification()
        del verification["components"]["schemas"]["Widget"]["properties"]["color"]
        self.publish(verification)

        report, _ = self.sync()

        message = self.commit_message()
        self.assertEqual(
            message,
            "feat(spec): sync API spec 2026-10-17\n"
            "\n"
            "api(spec): `GET /v3/widgets/` response `results[].color`: removed\n"
            "api(spec): `GET /v3/widgets/{widget_id}/` response `color`: removed\n"
            "api(spec): `POST /v3/widgets/` response `color`: removed\n",
        )
        self.assertNotIn("!", message.splitlines()[0], "an API change is never a major version (DESIGN.md 13)")
        self.assertNotIn("BREAKING", message)
        self.assertNotRegex(message, "[<>]", "release-please escapes angle brackets in the release notes")

    def test_every_breaking_change_reaches_the_release_notes_and_the_report(self) -> None:
        verification = base_verification()
        widget = verification["components"]["schemas"]["Widget"]["properties"]
        widget.update({f"field_{index:03}": {"type": "string"} for index in range(250)})
        self.install(verification)
        for index in range(250):
            del widget[f"field_{index:03}"]
        self.publish(verification)

        report, summary = self.sync()

        self.assertEqual(len(report.breaking), 750, "250 fields removed from the Widget of three operations")
        notes = self.commit_message().splitlines()[2:]
        self.assertEqual(notes, [f"api(spec): {change.describe()}" for change in report.breaking], "no cap (DESIGN.md 3.1)")
        breaking = self.section(summary, "Breaking changes")
        self.assertEqual(sum(line.startswith("- ") for line in breaking.splitlines()), 750)
        self.assertNotIn("more", breaking)

    def test_authentication_document_is_reported_but_never_deprecated(self) -> None:
        authentication = base_authentication()
        del authentication["paths"]["/session/"]["delete"]
        authentication["paths"]["/session/"]["get"]["x-didit-sdk"]["method"] = "retrieve_session"
        authentication["paths"]["/step-up/"] = {"post": {"operationId": "createStepUp", "responses": ok({"type": "object"})}}
        overlay_before = (self.openapi / "overlay.json").read_bytes()
        self.publish(base_verification(), authentication=authentication)

        report, summary = self.sync()

        self.assertIn(("authentication DELETE /session/", "authentication.revoke_session"), report.removed)
        self.assertIn(("authentication POST /step-up/", "no SDK naming"), report.added)
        self.assertEqual(self.changes(report), [("authentication DELETE /session/", "operation", "", "removed", "")])
        self.assertEqual(report.needs_naming, [], "the generator does not read authentication.json")
        self.assertEqual(report.deprecated, [])
        self.assertFalse((self.openapi / "deprecated-operations.json").exists())
        self.assertEqual(overlay_before, (self.openapi / "overlay.json").read_bytes())
        notes = self.section(summary, "Authentication module")
        self.assertIn("Added `authentication POST /step-up/`: no SDK naming", notes)
        self.assertIn("Removed `authentication DELETE /session/`: authentication.revoke_session", notes)
        self.assertIn("SDK naming of `authentication GET /session/` changes from `authentication.get_session` to `authentication.retrieve_session`", notes)
        self.assertEqual(report.commit_type, "feat")
        source = json.loads((self.openapi / "SOURCE.json").read_text("utf-8"))
        self.assertEqual(source["authentication.json"]["url"], AUTHENTICATION_URL)
        self.assertEqual(source["authentication.json"]["sha256"], hashlib.sha256((self.openapi / "authentication.json").read_bytes()).hexdigest())
        self.assertIn("`openapi/authentication.json`", summary)

    def test_without_write_nothing_changes(self) -> None:
        verification = base_verification()
        del verification["paths"]["/v3/gadgets/{gadget_id}/"]
        self.publish(verification)
        before = self.snapshot()

        report, summary = self.sync(write=False)

        self.assertTrue(report.changed)
        self.assertEqual(before, self.snapshot())
        self.assertIn("Dry run", summary)
        self.assertEqual(self.outputs()["changed"], "true")

    def test_invalid_upstream_fails_without_writing(self) -> None:
        (self.offline / "verification.json").write_text(json.dumps({"openapi": "3.0.0"}), "utf-8")
        before = self.snapshot()
        with redirect_stdout(io.StringIO()), mock.patch("sys.stderr", new=io.StringIO()) as stderr:
            code = spec_sync.main(["--root", str(self.root), "--offline", str(self.offline), "--write"])
        self.assertEqual(code, 2)
        self.assertIn("not an OpenAPI document", stderr.getvalue())
        self.assertEqual(before, self.snapshot())

    def test_command_line(self) -> None:
        verification = base_verification()
        verification["paths"]["/v3/gizmos/"] = {"get": {"operationId": "listGizmos", "responses": ok({"type": "object"})}}
        self.publish(verification)
        summary = self.tmp / "cli-summary.md"
        message = self.tmp / "cli-message.txt"
        result = subprocess.run(
            [
                sys.executable, str(CODEGEN / "spec_sync.py"), "--root", str(self.root), "--offline", str(self.offline), "--write",
                "--summary", str(summary), "--commit-message", str(message),
            ],
            capture_output=True,
            text=True,
            check=False,
        )  # fmt: skip
        self.assertEqual(result.returncode, 0, result.stderr)
        self.assertIn("1 added", result.stdout)
        self.assertIn("Commit type: feat(spec).", result.stdout)
        self.assertIn("`GET /v3/gizmos/`: no SDK naming", summary.read_text("utf-8"))
        self.assertEqual(message.read_text("utf-8"), "feat(spec): sync API spec " + self.outputs()["date"] + "\n")
        self.assertEqual(self.outputs()["changed"], "true")
        self.assertEqual(self.outputs()["needs_naming"], "true")
        self.assertEqual(self.outputs()["type"], "feat")


class RepositorySpecTest(unittest.TestCase):
    """The committed openapi/ files match the hashes in SOURCE.json, so a sync of identical upstream files changes nothing."""

    def test_committed_spec_is_consistent(self) -> None:
        tmp = Path(tempfile.mkdtemp(prefix="spec-sync-repo-"))
        self.addCleanup(shutil.rmtree, tmp, ignore_errors=True)
        shutil.copytree(REPO / "openapi", tmp / "openapi")
        upstream = tmp / "upstream"
        upstream.mkdir()
        for name in ("verification.json", "account.json", "authentication.json"):
            shutil.copyfile(REPO / "openapi" / name, upstream / name)
        with mock.patch.dict(os.environ, {}, clear=False):
            os.environ.pop("GITHUB_OUTPUT", None)
            os.environ.pop("GITHUB_STEP_SUMMARY", None)
            report = spec_sync.run(tmp, offline=upstream, write=True, now=NOW)
        self.assertFalse(report.changed, "openapi/SOURCE.json does not match the committed upstream files")



FIXTURES = CODEGEN / "tests" / "fixtures"
# openapi/verification.json of didit-protocol/sdk-python at these commits, byte for byte (the same pairs in all seven SDKs).
PINNED = {
    "9fe57fc69299601e59cc7a64c1db370fea5c7461": "12b2fdb05572755d61b93791f6964b7d883ba7b20f7ea9b31543903b6edab8a9",  # v1.0.1
    "e002a815773bbd1599256e2774046ee76520c6c8": "d1783bd862848198f7e5275c28f6a1bcdd59737c0d92f72bba3f6f3cf8b8ae3e",
    "fe9f57a1dfb6374bfd391750d2044fc7a206e4ea": "9f8cdf8be8157588facc8059c9bd306f3f516a3a5b66b78c8e63cf595ddb6627",
    "ccc799410f82eee1c25c7ce5abc6caa53846be6b": "1b0c7bdd8d7957bdf314651ebd7ecc491457810dd7a1430bce84feac9caea305",
}
# The API change of 2026-11-04 as (operation, field, kind): the list sdk-python #14 and sdk-go #8 printed for this pair.
API_CHANGE_2026_11_04 = [
    ("GET /v3/session/{sessionId}/decision/", "registry_checks[].company.registry_data", "now-null"),
    ("GET /v3/session/{sessionId}/decision/", "registry_checks[].ownership_structure", "now-null"),
    ("GET /v3/session/{sessionId}/decision/", "signatures[].confirmation.channel", "now-null"),
    ("POST /v3/email/risk/", "email.email_intelligence.reason_codes[]", "string->object"),
    ("POST /v3/email/risk/", "email.enrichment.reason_codes[]", "string->object"),
    ("POST /v3/kyb/select/", "kyb_registry.registry_data", "now-null"),
    ("POST /v3/kyb/shareholders/", "kyb_registry.registry_data", "now-null"),
    ("POST /v3/kyb/ubo/", "kyb_registry.registry_data", "now-null"),
    ("POST /v3/phone/risk/", "phone.enrichment.reason_codes[]", "string->object"),
    ("POST /v3/phone/risk/", "phone.phone_intelligence.reason_codes[]", "string->object"),
    ("POST /v3/session/import-shared/", "registry_checks[].company.registry_data", "now-null"),
    ("POST /v3/session/import-shared/", "registry_checks[].ownership_structure", "now-null"),
    ("POST /v3/session/import-shared/", "signatures[].confirmation.channel", "now-null"),
    ("POST /v3/session/{sessionId}/signatures/{nodeId}/validate/", "signatures[].confirmation.channel", "now-null"),
]


class PinnedUpstreamChangeTest(unittest.TestCase):
    """DESIGN.md 3.1 on two real upstream changes: every server SDK reports the same type and breaking changes for them."""

    def sync_pair(self, before: str, after: str) -> tuple[spec_sync.Report, str, str]:
        tmp = Path(tempfile.mkdtemp(prefix="spec-sync-pinned-"))
        self.addCleanup(shutil.rmtree, tmp, ignore_errors=True)
        openapi, upstream = tmp / "openapi", tmp / "upstream"
        openapi.mkdir()
        upstream.mkdir()
        shutil.copyfile(FIXTURES / f"verification-{before}.json", openapi / "verification.json")
        shutil.copyfile(FIXTURES / f"verification-{after}.json", upstream / "verification.json")
        source: dict[str, Any] = {"verification.json": {"url": VERIFICATION_URL, "sha256": PINNED[before]}}
        for name, url, document in (("account.json", ACCOUNT_URL, base_account()), ("authentication.json", AUTHENTICATION_URL, base_authentication())):
            (openapi / name).write_bytes(encode(document))
            (upstream / name).write_bytes(encode(document))
            source[name] = {"url": url, "sha256": hashlib.sha256(encode(document)).hexdigest()}
        (openapi / "SOURCE.json").write_text(json.dumps(source, indent=1), "utf-8")
        (openapi / "overlay.json").write_text(json.dumps({"description": "Empty.", "version": 1, "operations": {}}), "utf-8")
        summary, message = tmp / "summary.md", tmp / "commit-message.txt"
        with mock.patch.dict(os.environ, {}, clear=False), redirect_stdout(io.StringIO()):
            os.environ.pop("GITHUB_OUTPUT", None)
            os.environ.pop("GITHUB_STEP_SUMMARY", None)
            report = spec_sync.run(tmp, offline=upstream, summary_path=summary, commit_message_path=message, now=NOW)
        return report, summary.read_text("utf-8"), message.read_text("utf-8")

    def test_fixtures_are_the_pinned_upstream_documents(self) -> None:
        for commit, digest in PINNED.items():
            self.assertEqual(hashlib.sha256((FIXTURES / f"verification-{commit}.json").read_bytes()).hexdigest(), digest, commit)

    def test_api_change_of_2026_11_04_is_a_minor_release_listing_every_breaking_change(self) -> None:
        report, summary, message = self.sync_pair("9fe57fc69299601e59cc7a64c1db370fea5c7461", "e002a815773bbd1599256e2774046ee76520c6c8")

        self.assertEqual(report.commit_type, "feat")
        found = [(c.operation, c.field, c.detail if c.kind == spec_sync.TYPE_CHANGED else c.kind) for c in report.breaking]
        self.assertEqual(found, API_CHANGE_2026_11_04)
        self.assertEqual({c.location for c in report.breaking}, {"response"})
        self.assertTrue(summary.startswith("### Breaking changes\n"))
        self.assertIn(
            "- `POST /v3/email/risk/` response `email.enrichment.reason_codes[]`: type changed from string to object",
            summary,
        )
        lines = message.splitlines()
        self.assertEqual(lines[0], "feat(spec): sync API spec 2026-10-17", "feat without ! is a minor version")
        self.assertEqual(lines[1], "")
        self.assertEqual(lines[2:], [f"api(spec): {c.describe()}" for c in report.breaking])
        self.assertNotIn("BREAKING", message)

    def test_documentation_only_change_of_2026_11_06_releases_nothing(self) -> None:
        report, summary, message = self.sync_pair("fe9f57a1dfb6374bfd391750d2044fc7a206e4ea", "ccc799410f82eee1c25c7ce5abc6caa53846be6b")

        self.assertTrue(report.changed)
        self.assertEqual([key for key, _ in report.changed_ops], ["POST /v3/poa/"], "only the descriptions of POST /v3/poa/ changed")
        self.assertEqual(report.commit_type, "chore")
        self.assertEqual(report.breaking, [])
        self.assertIn("### Breaking changes\n\nChanges that can break typed code.", summary)
        self.assertIn("\n\nNone detected.\n", summary)
        self.assertEqual(message, "chore(spec): sync API spec 2026-10-17\n")


class SyncGuardTest(unittest.TestCase):
    def test_only_bot_commits_allow_branch_update(self) -> None:
        workflow = (REPO / ".github/workflows/spec-sync.yml").read_text("utf-8")
        guard = workflow.split("id: guard", 1)[1].split("run: |\n", 1)[1].split("\n\n", 1)[0]
        # An open PR and changed upstream inputs make the guard decisive.
        stub = """
        gh() {
          case "$1" in
            pr) jq -r "${@: -1}" <<< "$PULLS" ;;
            api)
              if [ "$3" = --jq ]; then jq -r "$4" <<< "$RESPONSE"; else echo "$RESPONSE"; fi
              return "$STATUS" ;;
            *) return 99 ;;
          esac
        }
        """

        def comparison(*authors: str | None) -> str:
            commits = [{"commit": {"author": {"email": email}}} for email in authors]
            return json.dumps({"total_commits": len(commits), "commits": commits})

        own = {"number": 42, "isCrossRepository": False}
        fork = {"number": 43, "isCrossRepository": True}
        for pulls, response, status, expected in [
            ([], "", 1, "skip=false"),
            ([fork], "", 1, "skip=false"),
            ([fork, own], comparison("bot", "human"), 0, "skip=true"),
            ([own], comparison("bot"), 1, ""),
            ([own], "", 0, ""),
            ([own], "{}", 0, ""),
            ([own], '{"total_commits": 1, "commits": []}', 0, ""),
            ([own], comparison("bot"), 0, "skip=false"),
            ([own], comparison("bot", "human"), 0, "skip=true"),
            ([own], comparison(None), 0, "skip=true"),
            ([own], comparison(), 0, "skip=false"),
        ]:
            with self.subTest(pulls=pulls, response=response, status=status), tempfile.TemporaryDirectory() as tmp:
                output = Path(tmp) / "output"
                output.touch()
                result = subprocess.run(
                    ["bash", "-eo", "pipefail", "-c", stub + guard],
                    env=dict(
                        os.environ, BOT_EMAIL="bot", GITHUB_OUTPUT=str(output),
                        PULLS=json.dumps(pulls), RESPONSE=response, STATUS=str(status),
                    ),
                    capture_output=True, text=True, timeout=10,
                )
                if expected:
                    self.assertEqual(result.returncode, 0, result.stderr)
                else:
                    self.assertNotEqual(result.returncode, 0)
                self.assertEqual(output.read_text().strip(), expected)


class ReleaseConfigTest(unittest.TestCase):
    """release-please-config.json turns the spec sync commit into the release DESIGN.md section 13 describes."""

    def test_breaking_api_changes_have_their_own_release_notes_section(self) -> None:
        config = json.loads((REPO / "release-please-config.json").read_text("utf-8"))
        sections = {entry["type"]: entry for entry in config["changelog-sections"]}
        self.assertEqual(sections["api"]["section"], "API changes that can break typed code")
        self.assertFalse(sections["api"].get("hidden", False))
        self.assertEqual(sections["feat"]["section"], "Features")
        # release-please hides types without a visible section, so a chore(spec) sync on its own proposes no release.
        self.assertFalse("chore" in sections and not sections["chore"].get("hidden", False))


if __name__ == "__main__":
    unittest.main()
