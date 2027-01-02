# Changelog

## [1.122.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.121.0...v1.122.0) (2027-01-02)


### Features

* **spec:** sync API spec 2027-01-02 ([19f291f](https://github.com/didit-protocol/sdk-dotnet/commit/19f291f096ea2d8f0fe26ab6d49c89c8e8cfd5dc))


### API changes that can break typed code

* **spec:** `POST /v3/phone/risk/` request `tier`: enum value `"social"` removed ([19f291f](https://github.com/didit-protocol/sdk-dotnet/commit/19f291f096ea2d8f0fe26ab6d49c89c8e8cfd5dc))

## [1.121.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.120.0...v1.121.0) (2027-01-02)


### Features

* **spec:** sync API spec 2027-01-01 ([30c6689](https://github.com/didit-protocol/sdk-dotnet/commit/30c66898646414cd7deab8479bd67a1d67c1b510))


### API changes that can break typed code

* **spec:** `GET /v3/session/{sessionId}/decision/` response `id_verifications[].personal_number`: can now be null ([30c6689](https://github.com/didit-protocol/sdk-dotnet/commit/30c66898646414cd7deab8479bd67a1d67c1b510))
* **spec:** `POST /v3/session/import-shared/` response `id_verifications[].personal_number`: can now be null ([30c6689](https://github.com/didit-protocol/sdk-dotnet/commit/30c66898646414cd7deab8479bd67a1d67c1b510))

## [1.120.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.119.0...v1.120.0) (2026-12-31)


### Features

* **spec:** sync API spec 2026-12-31 ([70a84e9](https://github.com/didit-protocol/sdk-dotnet/commit/70a84e921944031e95c5ae70aafea1aa4f464685))

## [1.119.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.118.0...v1.119.0) (2026-12-31)


### Features

* **spec:** sync API spec 2026-12-31 ([141c2f8](https://github.com/didit-protocol/sdk-dotnet/commit/141c2f89d89fd73ddb631c3e5ecc92fbf4881127))

## [1.118.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.117.0...v1.118.0) (2026-12-30)


### Features

* **spec:** sync API spec 2026-12-30 ([91b4d32](https://github.com/didit-protocol/sdk-dotnet/commit/91b4d32df420370c17469109b185aa5ce441edb2))

## [1.117.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.116.0...v1.117.0) (2026-12-30)


### Features

* **spec:** sync API spec 2026-12-30 ([365b9a4](https://github.com/didit-protocol/sdk-dotnet/commit/365b9a4cf24cd71ada7b76623134806add202bf9))

## [1.116.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.115.0...v1.116.0) (2026-12-26)


### Features

* **spec:** sync API spec 2026-12-26 ([cd0dd79](https://github.com/didit-protocol/sdk-dotnet/commit/cd0dd795c8cb634c7b1467d92c3a446b7c534fd9))


### Documentation

* compare payout amounts exactly in the step-up example ([f4c670b](https://github.com/didit-protocol/sdk-dotnet/commit/f4c670bf24a49a48768cda0f3f5223e11db02b96))
* the step-up example checks the rule, amount and currency ([21b7054](https://github.com/didit-protocol/sdk-dotnet/commit/21b705407d99cf4b311b173268a4e33becbc4c90))
* validate step-up decisions in the payout example ([e4088ca](https://github.com/didit-protocol/sdk-dotnet/commit/e4088caa0cb992513373196d8c83ab10ac828ff1))

## [1.115.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.114.0...v1.115.0) (2026-12-26)


### Features

* **webhooks:** type the wallet.alert.triggered event ([e2e72ff](https://github.com/didit-protocol/sdk-dotnet/commit/e2e72ff4fb504998670d8a9d819b3fbec2147fe0))

## [1.114.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.113.1...v1.114.0) (2026-12-26)


### Features

* **spec:** sync API spec 2026-12-26 ([43b7297](https://github.com/didit-protocol/sdk-dotnet/commit/43b729765c1cf6ccfa7231d796d3d3e6459e6081))

## [1.113.1](https://github.com/didit-protocol/sdk-dotnet/compare/v1.113.0...v1.113.1) (2026-12-26)


### Bug Fixes

* enforce attempt timeout during multipart stream preparation ([#418](https://github.com/didit-protocol/sdk-dotnet/issues/418)) ([e98e040](https://github.com/didit-protocol/sdk-dotnet/commit/e98e040722f9e28d2cc6205458c6b9463c14e7f8))

## [1.113.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.112.0...v1.113.0) (2026-12-26)


### Features

* **spec:** sync API spec 2026-12-26 ([3abf158](https://github.com/didit-protocol/sdk-dotnet/commit/3abf158d815b43af2bcbfbc87d2cb2c8d9a5ae3b))

## [1.112.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.111.0...v1.112.0) (2026-12-26)


### Features

* **spec:** sync API spec 2026-12-25 ([ee2b2b0](https://github.com/didit-protocol/sdk-dotnet/commit/ee2b2b08c4c58300ac20c62210c285ae8773d3ee))
* **spec:** sync API spec 2026-12-26 ([bd007d4](https://github.com/didit-protocol/sdk-dotnet/commit/bd007d416925a38b692cc8607be658a6e85e3831))


### API changes that can break typed code

* **spec:** `POST /v3/poa/` response `poa.poa_parsed_address.formatted_address`: removed ([bd007d4](https://github.com/didit-protocol/sdk-dotnet/commit/bd007d416925a38b692cc8607be658a6e85e3831))
* **spec:** `POST /v3/poa/` response `poa.poa_parsed_address.raw_results`: removed ([bd007d4](https://github.com/didit-protocol/sdk-dotnet/commit/bd007d416925a38b692cc8607be658a6e85e3831))

## [1.111.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.110.0...v1.111.0) (2026-12-25)


### Features

* **spec:** sync API spec 2026-12-25 ([e257b87](https://github.com/didit-protocol/sdk-dotnet/commit/e257b873d4ed305d01283a049915e9ad73c4e18a))

## [1.110.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.109.0...v1.110.0) (2026-12-24)


### Features

* **spec:** sync API spec 2026-12-24 ([a132404](https://github.com/didit-protocol/sdk-dotnet/commit/a1324042c183d6852bcc0be88c005b9d1efaa6d4))

## [1.109.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.108.0...v1.109.0) (2026-12-24)


### Features

* **spec:** sync API spec 2026-12-24 ([475fc16](https://github.com/didit-protocol/sdk-dotnet/commit/475fc168a3ab23ebb0820c1c0a628cc1698d79af))

## [1.108.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.107.0...v1.108.0) (2026-12-24)


### Features

* **spec:** sync API spec 2026-12-24 ([ecea2e2](https://github.com/didit-protocol/sdk-dotnet/commit/ecea2e2964c17144343aefc4a0d7f190af611022))

## [1.107.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.106.0...v1.107.0) (2026-12-24)


### Features

* **spec:** sync API spec 2026-12-24 ([e9660af](https://github.com/didit-protocol/sdk-dotnet/commit/e9660af5ad13822a5482e72d255592fc4bb71c39))

## [1.106.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.105.0...v1.106.0) (2026-12-24)


### Features

* **spec:** sync API spec 2026-12-24 ([aa1acf4](https://github.com/didit-protocol/sdk-dotnet/commit/aa1acf449f694930f59830816fc1a96882fea220))


### API changes that can break typed code

* **spec:** `GET /v3/session/{sessionId}/decision/` response `signatures[].documents[].fields[].value_unavailable_reason`: enum value `"source_empty"` removed ([aa1acf4](https://github.com/didit-protocol/sdk-dotnet/commit/aa1acf449f694930f59830816fc1a96882fea220))
* **spec:** `POST /v3/session/{sessionId}/signatures/{nodeId}/signers/{signerId}/resend/` response `signatures[].documents[].fields[].value_unavailable_reason`: enum value `"source_empty"` removed ([aa1acf4](https://github.com/didit-protocol/sdk-dotnet/commit/aa1acf449f694930f59830816fc1a96882fea220))
* **spec:** `POST /v3/session/{sessionId}/signatures/{nodeId}/validate/` response `signatures[].documents[].fields[].value_unavailable_reason`: enum value `"source_empty"` removed ([aa1acf4](https://github.com/didit-protocol/sdk-dotnet/commit/aa1acf449f694930f59830816fc1a96882fea220))
* **spec:** `POST /v3/session/{sessionId}/signatures/{nodeId}/void/` response `signatures[].documents[].fields[].value_unavailable_reason`: enum value `"source_empty"` removed ([aa1acf4](https://github.com/didit-protocol/sdk-dotnet/commit/aa1acf449f694930f59830816fc1a96882fea220))
* **spec:** `POST /v3/session/import-shared/` response `signatures[].documents[].fields[].value_unavailable_reason`: enum value `"source_empty"` removed ([aa1acf4](https://github.com/didit-protocol/sdk-dotnet/commit/aa1acf449f694930f59830816fc1a96882fea220))

## [1.105.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.104.0...v1.105.0) (2026-12-23)


### Features

* **spec:** sync API spec 2026-12-23 ([3118d19](https://github.com/didit-protocol/sdk-dotnet/commit/3118d1935e55be0533ca7082bbcf188792c5f333))

## [1.104.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.103.0...v1.104.0) (2026-12-23)


### Features

* **spec:** sync API spec 2026-12-23 ([f3502d2](https://github.com/didit-protocol/sdk-dotnet/commit/f3502d27281cdbaf4a76579ce069ec5b475572ec))


### API changes that can break typed code

* **spec:** `POST /v3/id-verification/` response `id_verification.barcodes[].data_raw`: removed ([f3502d2](https://github.com/didit-protocol/sdk-dotnet/commit/f3502d27281cdbaf4a76579ce069ec5b475572ec))

## [1.103.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.102.0...v1.103.0) (2026-12-23)


### Features

* **spec:** sync API spec 2026-12-23 ([de7ca00](https://github.com/didit-protocol/sdk-dotnet/commit/de7ca00f60d04cc94a2e6c5a96672f68cc325e23))

## [1.102.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.101.0...v1.102.0) (2026-12-22)


### Features

* **spec:** sync API spec 2026-12-22 ([ee6b934](https://github.com/didit-protocol/sdk-dotnet/commit/ee6b9349f9bbeafc881340d25459c629c55a711f))

## [1.101.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.100.0...v1.101.0) (2026-12-22)


### Features

* **spec:** sync API spec 2026-12-22 ([fcad6fd](https://github.com/didit-protocol/sdk-dotnet/commit/fcad6fde7d63e91475ac147058b1e805e01615a9))

## [1.100.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.99.0...v1.100.0) (2026-12-22)


### Features

* **spec:** sync API spec 2026-12-22 ([0cea87c](https://github.com/didit-protocol/sdk-dotnet/commit/0cea87c35dbeb2f2adb7813dad91004e00715f4d))


### API changes that can break typed code

* **spec:** `GET /v3/session/{sessionId}/decision/` response `signatures[].signer.name_source`: enum value `"verified_id"` removed ([0cea87c](https://github.com/didit-protocol/sdk-dotnet/commit/0cea87c35dbeb2f2adb7813dad91004e00715f4d))
* **spec:** `POST /v3/session/{sessionId}/signatures/{nodeId}/signers/{signerId}/resend/` response `signatures[].signer.name_source`: enum value `"verified_id"` removed ([0cea87c](https://github.com/didit-protocol/sdk-dotnet/commit/0cea87c35dbeb2f2adb7813dad91004e00715f4d))
* **spec:** `POST /v3/session/{sessionId}/signatures/{nodeId}/validate/` response `signatures[].signer.name_source`: enum value `"verified_id"` removed ([0cea87c](https://github.com/didit-protocol/sdk-dotnet/commit/0cea87c35dbeb2f2adb7813dad91004e00715f4d))
* **spec:** `POST /v3/session/{sessionId}/signatures/{nodeId}/void/` response `signatures[].signer.name_source`: enum value `"verified_id"` removed ([0cea87c](https://github.com/didit-protocol/sdk-dotnet/commit/0cea87c35dbeb2f2adb7813dad91004e00715f4d))
* **spec:** `POST /v3/session/` response `signers[].name`: can now be null ([0cea87c](https://github.com/didit-protocol/sdk-dotnet/commit/0cea87c35dbeb2f2adb7813dad91004e00715f4d))
* **spec:** `POST /v3/session/import-shared/` response `signatures[].signer.name_source`: enum value `"verified_id"` removed ([0cea87c](https://github.com/didit-protocol/sdk-dotnet/commit/0cea87c35dbeb2f2adb7813dad91004e00715f4d))

## [1.99.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.98.0...v1.99.0) (2026-12-22)


### Features

* **spec:** sync API spec 2026-12-22 ([027f5c0](https://github.com/didit-protocol/sdk-dotnet/commit/027f5c0b774150458b52c4bd1da9603cd9b69da8))

## [1.98.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.97.0...v1.98.0) (2026-12-21)


### Features

* **spec:** sync API spec 2026-12-21 ([87a7285](https://github.com/didit-protocol/sdk-dotnet/commit/87a728577cb8a33900a4ad6d9ac236be93171ac3))


### API changes that can break typed code

* **spec:** `GET /v3/session/{sessionId}/decision/` response `signatures[].documents[].fields[].role`: can now be null ([87a7285](https://github.com/didit-protocol/sdk-dotnet/commit/87a728577cb8a33900a4ad6d9ac236be93171ac3))
* **spec:** `POST /v3/session/{sessionId}/signatures/{nodeId}/validate/` response `signatures[].documents[].fields[].role`: can now be null ([87a7285](https://github.com/didit-protocol/sdk-dotnet/commit/87a728577cb8a33900a4ad6d9ac236be93171ac3))
* **spec:** `POST /v3/session/import-shared/` response `signatures[].documents[].fields[].role`: can now be null ([87a7285](https://github.com/didit-protocol/sdk-dotnet/commit/87a728577cb8a33900a4ad6d9ac236be93171ac3))

## [1.97.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.96.0...v1.97.0) (2026-12-21)


### Features

* **spec:** sync API spec 2026-12-21 ([1ccb127](https://github.com/didit-protocol/sdk-dotnet/commit/1ccb127f6eb48d8eb7816fc6c187d2e2f48affb6))

## [1.96.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.95.0...v1.96.0) (2026-12-21)


### Features

* **spec:** sync API spec 2026-12-21 ([71e2652](https://github.com/didit-protocol/sdk-dotnet/commit/71e2652be63c8fa08e2a0e469d048dbde568a671))

## [1.95.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.94.0...v1.95.0) (2026-12-21)


### Features

* **spec:** sync API spec 2026-12-21 ([d69cad6](https://github.com/didit-protocol/sdk-dotnet/commit/d69cad64d8699178a28bc604318d831e292317ed))

## [1.94.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.93.0...v1.94.0) (2026-12-20)


### Features

* **spec:** sync API spec 2026-12-20 ([0d8bcb3](https://github.com/didit-protocol/sdk-dotnet/commit/0d8bcb38b01911f1a2517d6daad54894c28ac911))


### API changes that can break typed code

* **spec:** `GET /v3/organization/bank-verification-coverage/{country}/` response `banks[].logo_url`: can now be null ([0d8bcb3](https://github.com/didit-protocol/sdk-dotnet/commit/0d8bcb38b01911f1a2517d6daad54894c28ac911))

## [1.93.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.92.0...v1.93.0) (2026-12-20)


### Features

* **spec:** sync API spec 2026-12-20 ([28d1e6b](https://github.com/didit-protocol/sdk-dotnet/commit/28d1e6bc670db58445729e32f5926f713f6d15cf))


### API changes that can break typed code

* **spec:** `GET /v3/session/{sessionId}/decision/` response `face_matches[].source_image`: can now be null ([28d1e6b](https://github.com/didit-protocol/sdk-dotnet/commit/28d1e6bc670db58445729e32f5926f713f6d15cf))
* **spec:** `POST /v3/session/import-shared/` response `face_matches[].source_image`: can now be null ([28d1e6b](https://github.com/didit-protocol/sdk-dotnet/commit/28d1e6bc670db58445729e32f5926f713f6d15cf))

## [1.92.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.91.0...v1.92.0) (2026-12-20)


### Features

* **spec:** sync API spec 2026-12-20 ([71b14ee](https://github.com/didit-protocol/sdk-dotnet/commit/71b14ee17132adf3f6028f50c3fd2edee0943096))

## [1.91.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.90.0...v1.91.0) (2026-12-20)


### Features

* **spec:** sync API spec 2026-12-20 ([fcf2b25](https://github.com/didit-protocol/sdk-dotnet/commit/fcf2b2539a1c0ab8c8e595fa65895da71c8d5560))


### API changes that can break typed code

* **spec:** `GET /v3/session/{sessionId}/decision/` response `liveness_checks[].video_url`: can now be null ([fcf2b25](https://github.com/didit-protocol/sdk-dotnet/commit/fcf2b2539a1c0ab8c8e595fa65895da71c8d5560))
* **spec:** `POST /v3/session/import-shared/` response `liveness_checks[].video_url`: can now be null ([fcf2b25](https://github.com/didit-protocol/sdk-dotnet/commit/fcf2b2539a1c0ab8c8e595fa65895da71c8d5560))

## [1.90.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.89.0...v1.90.0) (2026-12-20)


### Features

* **spec:** sync API spec 2026-12-20 ([ee2f2db](https://github.com/didit-protocol/sdk-dotnet/commit/ee2f2db76b93058cababe3f2b41c91765b071eb7))

## [1.89.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.88.0...v1.89.0) (2026-12-19)


### Features

* **spec:** sync API spec 2026-12-19 ([a9dd7b7](https://github.com/didit-protocol/sdk-dotnet/commit/a9dd7b778649fc996d1f9da23001159f736d28e2))

## [1.88.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.87.0...v1.88.0) (2026-12-19)


### Features

* **spec:** sync API spec 2026-12-19 ([1354148](https://github.com/didit-protocol/sdk-dotnet/commit/1354148630b8e1967fe8a133b776796f67d42d31))

## [1.87.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.86.0...v1.87.0) (2026-12-18)


### Features

* **spec:** sync API spec 2026-12-18 ([c5158c6](https://github.com/didit-protocol/sdk-dotnet/commit/c5158c6774dd2df608db1c838d4f3a857f691a91))

## [1.86.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.85.0...v1.86.0) (2026-12-18)


### Features

* **spec:** sync API spec 2026-12-18 ([ca66a57](https://github.com/didit-protocol/sdk-dotnet/commit/ca66a57a2bb62430b712233ef9622743d8cf8d20))

## [1.85.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.84.0...v1.85.0) (2026-12-17)


### Features

* **webhooks:** read connection_ids from bank.link events ([fedc131](https://github.com/didit-protocol/sdk-dotnet/commit/fedc131331e3fd39b910312395b052c26b30f02f))


### Bug Fixes

* **webhooks:** skip a connection_ids entry that is not valid Unicode; list connection_ids in 16.3 ([4682d12](https://github.com/didit-protocol/sdk-dotnet/commit/4682d120c48a486b2eaf2c4ff20b7c528a0da9e3))

## [1.84.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.83.0...v1.84.0) (2026-12-17)


### Features

* **spec:** sync API spec 2026-12-17 ([e54433e](https://github.com/didit-protocol/sdk-dotnet/commit/e54433e16862e503104ee4e2b24f3cd21f357c37))

## [1.83.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.82.0...v1.83.0) (2026-12-17)


### Features

* **spec:** sync API spec 2026-12-17 ([860dafe](https://github.com/didit-protocol/sdk-dotnet/commit/860dafe684f92f39fb1d338bdad81dcac93cd277))

## [1.82.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.81.0...v1.82.0) (2026-12-16)


### Features

* **spec:** sync API spec 2026-12-16 ([c663b1b](https://github.com/didit-protocol/sdk-dotnet/commit/c663b1bd890b8eb6b037d9ef01860edbedc24963))

## [1.81.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.80.0...v1.81.0) (2026-12-16)


### Features

* **spec:** sync API spec 2026-12-16 ([5938d15](https://github.com/didit-protocol/sdk-dotnet/commit/5938d158e729560825e11781a14bb9f69d71e97a))

## [1.80.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.79.0...v1.80.0) (2026-12-14)


### Features

* **spec:** sync API spec 2026-12-14 ([a91fa2c](https://github.com/didit-protocol/sdk-dotnet/commit/a91fa2c23952896eb1587d360d1552fb40ddb4c9))

## [1.79.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.78.0...v1.79.0) (2026-12-12)


### Features

* **spec:** sync API spec 2026-12-12 ([5574e16](https://github.com/didit-protocol/sdk-dotnet/commit/5574e1613720dae016bdafa2e83fbaafa1b3721d))

## [1.78.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.77.0...v1.78.0) (2026-12-12)


### Features

* **spec:** sync API spec 2026-12-12 ([3842bfe](https://github.com/didit-protocol/sdk-dotnet/commit/3842bfe7503ad03e554a4f87bef675e5a66415cd))

## [1.77.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.76.0...v1.77.0) (2026-12-11)


### Features

* **spec:** sync API spec 2026-12-11 ([8fabc32](https://github.com/didit-protocol/sdk-dotnet/commit/8fabc32a7e90327f4ab2b4194ededf02741c9609))

## [1.76.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.75.0...v1.76.0) (2026-12-10)


### Features

* **spec:** sync API spec 2026-12-10 ([8e6d7dc](https://github.com/didit-protocol/sdk-dotnet/commit/8e6d7dc65664d1366982f7bb31c6a8f82ae0b849))

## [1.75.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.74.0...v1.75.0) (2026-12-08)


### Features

* **spec:** sync API spec 2026-12-08 ([ca48fff](https://github.com/didit-protocol/sdk-dotnet/commit/ca48fff1ed08c2fdf98c292319333bcb408abb71))

## [1.74.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.73.0...v1.74.0) (2026-12-08)


### Features

* **spec:** sync API spec 2026-12-08 ([63eb101](https://github.com/didit-protocol/sdk-dotnet/commit/63eb101f4ba834e6e67bc4aeea4720eb6f8ed18a))
* **webhooks:** type alert webhooks and verify their signatures ([d71d090](https://github.com/didit-protocol/sdk-dotnet/commit/d71d09087cd179e09645b2a80fee68e3e8b66845))

## [1.73.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.72.0...v1.73.0) (2026-12-08)


### Features

* **spec:** sync API spec 2026-12-08 ([29b3b0f](https://github.com/didit-protocol/sdk-dotnet/commit/29b3b0fbcd33be234c26b2fc72775b6213f7df78))

## [1.72.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.71.0...v1.72.0) (2026-12-06)


### Features

* **spec:** sync API spec 2026-12-06 ([c0d4e94](https://github.com/didit-protocol/sdk-dotnet/commit/c0d4e94f7fc931fac72c3cef4c82193737278751))

## [1.71.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.70.0...v1.71.0) (2026-12-06)


### Features

* **spec:** sync API spec 2026-12-06 ([3d9b206](https://github.com/didit-protocol/sdk-dotnet/commit/3d9b20680144538fb7b284026a52e98c9a054700))

## [1.70.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.69.0...v1.70.0) (2026-12-06)


### Features

* **spec:** sync API spec 2026-12-06 ([487abb0](https://github.com/didit-protocol/sdk-dotnet/commit/487abb05319aaa78c2ee6648c7c1af9871e26234))

## [1.69.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.68.0...v1.69.0) (2026-12-01)


### Features

* **spec:** sync API spec 2026-12-01 ([63c33af](https://github.com/didit-protocol/sdk-dotnet/commit/63c33afa7c0fffbc6a7388abb5bb2b251187e234))

## [1.68.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.67.0...v1.68.0) (2026-11-30)


### Features

* **spec:** sync API spec 2026-11-30 ([4330451](https://github.com/didit-protocol/sdk-dotnet/commit/43304511f8c6ce9ec127da217d35b57c4d347c3b))

## [1.67.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.66.0...v1.67.0) (2026-11-29)


### Features

* **spec:** sync API spec 2026-11-29 ([6f4106b](https://github.com/didit-protocol/sdk-dotnet/commit/6f4106b20a64a9fc5840f1b24a005da589ae4168))

## [1.66.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.65.0...v1.66.0) (2026-11-28)


### Features

* **spec:** sync API spec 2026-11-28 ([6d09dcb](https://github.com/didit-protocol/sdk-dotnet/commit/6d09dcbb3732258981ef8d3d16a558b7b7792afa))

## [1.65.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.64.0...v1.65.0) (2026-11-28)


### Features

* **spec:** sync API spec 2026-11-28 ([be853ef](https://github.com/didit-protocol/sdk-dotnet/commit/be853ef269f5cd81eef9b890bc4f2d6b14b6fcdb))

## [1.64.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.63.0...v1.64.0) (2026-11-28)


### Features

* **spec:** sync API spec 2026-11-28 ([64d9663](https://github.com/didit-protocol/sdk-dotnet/commit/64d9663fe82cf775e13918b7d57a7c87551e6bf5))

## [1.63.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.62.0...v1.63.0) (2026-11-27)


### Features

* **spec:** sync API spec 2026-11-27 ([ef965cf](https://github.com/didit-protocol/sdk-dotnet/commit/ef965cf606d49bebe8142c59b7da159e94c60aed))

## [1.62.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.61.0...v1.62.0) (2026-11-26)


### Features

* **spec:** sync API spec 2026-11-26 ([ce7545b](https://github.com/didit-protocol/sdk-dotnet/commit/ce7545b43fa5c2aea7565ecf13bfe4d924463b15))

## [1.61.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.60.0...v1.61.0) (2026-11-26)


### Features

* **spec:** sync API spec 2026-11-26 ([5569ad8](https://github.com/didit-protocol/sdk-dotnet/commit/5569ad88872cdbcf5dcced593abdebee9943993d))

## [1.60.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.59.0...v1.60.0) (2026-11-25)


### Features

* **spec:** sync API spec 2026-11-25 ([cefe67d](https://github.com/didit-protocol/sdk-dotnet/commit/cefe67d90a2778ed09b9b8574eea00861d8ef575))


### API changes that can break typed code

* **spec:** `GET /v1/sandbox/scenarios/` response `sample_identity.documents[].document_name`: removed ([cefe67d](https://github.com/didit-protocol/sdk-dotnet/commit/cefe67d90a2778ed09b9b8574eea00861d8ef575))
* **spec:** `GET /v3/sessions/` query parameter `document_name`: removed ([cefe67d](https://github.com/didit-protocol/sdk-dotnet/commit/cefe67d90a2778ed09b9b8574eea00861d8ef575))
* **spec:** `POST /v3/sessions/delete/` request `filter_document_name`: removed ([cefe67d](https://github.com/didit-protocol/sdk-dotnet/commit/cefe67d90a2778ed09b9b8574eea00861d8ef575))

## [1.59.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.58.0...v1.59.0) (2026-11-25)


### Features

* **spec:** sync API spec 2026-11-25 ([0bf70f1](https://github.com/didit-protocol/sdk-dotnet/commit/0bf70f17cfd7152584c207faeb61e74d692d5517))

## [1.58.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.57.0...v1.58.0) (2026-11-25)


### Features

* **spec:** sync API spec 2026-11-25 ([d75857c](https://github.com/didit-protocol/sdk-dotnet/commit/d75857cb714a83b81357c592f20e49ae6de36b89))

## [1.57.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.56.0...v1.57.0) (2026-11-25)


### Features

* **spec:** sync API spec 2026-11-25 ([6fcf02a](https://github.com/didit-protocol/sdk-dotnet/commit/6fcf02a99da449fd64d5a0ddb41cad9c54715b51))

## [1.56.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.55.0...v1.56.0) (2026-11-25)


### Features

* **spec:** sync API spec 2026-11-25 ([eee56fc](https://github.com/didit-protocol/sdk-dotnet/commit/eee56fc00b70e7fbf476e03cd33fdc2c07c88aee))

## [1.55.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.54.0...v1.55.0) (2026-11-25)


### Features

* **spec:** sync API spec 2026-11-25 ([3697dad](https://github.com/didit-protocol/sdk-dotnet/commit/3697dad2055d203125703199f26b66ee914d7550))

## [1.54.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.53.0...v1.54.0) (2026-11-25)


### Features

* **spec:** sync API spec 2026-11-25 ([5409245](https://github.com/didit-protocol/sdk-dotnet/commit/54092459e24f4a1f983d99e10736a42437eb40f9))

## [1.53.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.52.0...v1.53.0) (2026-11-25)


### Features

* **spec:** sync API spec 2026-11-25 ([fe6e7f3](https://github.com/didit-protocol/sdk-dotnet/commit/fe6e7f3a5c373356fe5c5e8b37c63ce33fee8ab2))

## [1.52.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.51.0...v1.52.0) (2026-11-25)


### Features

* **webhooks:** Bank link and connection event fields (renews_connection_id, ends_at, unpaid) in the hand-written webhook events [sdk-dotnet ([#179](https://github.com/didit-protocol/sdk-dotnet/issues/179)) ([7172a60](https://github.com/didit-protocol/sdk-dotnet/commit/7172a605f220fb44b30c6cf0294e239e452dc6d2))

## [1.51.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.50.0...v1.51.0) (2026-11-24)


### Features

* **spec:** sync API spec 2026-11-24 ([b29cffa](https://github.com/didit-protocol/sdk-dotnet/commit/b29cffaa02199337ed7e63ced708bc39429a413d))

## [1.50.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.49.0...v1.50.0) (2026-11-24)


### Features

* **spec:** sync API spec 2026-11-24 ([8cf5903](https://github.com/didit-protocol/sdk-dotnet/commit/8cf59030a95b788d9eb6e301da03994e395f26e4))

## [1.49.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.48.0...v1.49.0) (2026-11-24)


### Features

* **spec:** sync API spec 2026-11-24 ([a0b556c](https://github.com/didit-protocol/sdk-dotnet/commit/a0b556c8ecf180fe18cf26e19f7d482a800d3f65))
* **spec:** sync API spec 2026-11-24 ([d18435c](https://github.com/didit-protocol/sdk-dotnet/commit/d18435c287ef856ce2f63532add76407ed8d67ee))

## [1.48.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.47.0...v1.48.0) (2026-11-24)


### Features

* **spec:** sync API spec 2026-11-24 ([eca583c](https://github.com/didit-protocol/sdk-dotnet/commit/eca583cff29d7941abbe5c54a0a094a085b4bf4c))

## [1.47.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.46.0...v1.47.0) (2026-11-24)


### Features

* **spec:** sync API spec 2026-11-24 ([98d389d](https://github.com/didit-protocol/sdk-dotnet/commit/98d389dc4822204753e6ea68ae77032cbb95b0dc))

## [1.46.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.45.0...v1.46.0) (2026-11-24)


### Features

* **spec:** sync API spec 2026-11-24 ([f399368](https://github.com/didit-protocol/sdk-dotnet/commit/f39936836e60c7ea4f0f0794bd0f4bbd3ff04071))
* **spec:** sync API spec 2026-11-24 ([5f2e1c6](https://github.com/didit-protocol/sdk-dotnet/commit/5f2e1c6220e3254b0d09a2fcd3ccc6b02b7f6666))

## [1.45.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.44.0...v1.45.0) (2026-11-24)


### Features

* **spec:** sync API spec 2026-11-24 ([a660a02](https://github.com/didit-protocol/sdk-dotnet/commit/a660a02432ecb088dea03716bd34cbc3edfd6e7e))

## [1.44.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.43.0...v1.44.0) (2026-11-24)


### Features

* **spec:** sync API spec 2026-11-24 ([9f858b9](https://github.com/didit-protocol/sdk-dotnet/commit/9f858b9ffa0f43659bcb071dc4aea9ce7b9b78a0))


### API changes that can break typed code

* **spec:** `DELETE /v3/phone/factors/{factor_id}/`: operation removed ([9f858b9](https://github.com/didit-protocol/sdk-dotnet/commit/9f858b9ffa0f43659bcb071dc4aea9ce7b9b78a0))
* **spec:** `DELETE /v3/phone/network/registrations/{registration_id}/test-numbers/{phone_number}/`: operation removed ([9f858b9](https://github.com/didit-protocol/sdk-dotnet/commit/9f858b9ffa0f43659bcb071dc4aea9ce7b9b78a0))
* **spec:** `DELETE /v3/phone/sdk-keys/{key_id}/`: operation removed ([9f858b9](https://github.com/didit-protocol/sdk-dotnet/commit/9f858b9ffa0f43659bcb071dc4aea9ce7b9b78a0))
* **spec:** `GET /v3/phone/factors/{factor_id}/`: operation removed ([9f858b9](https://github.com/didit-protocol/sdk-dotnet/commit/9f858b9ffa0f43659bcb071dc4aea9ce7b9b78a0))
* **spec:** `GET /v3/phone/factors/`: operation removed ([9f858b9](https://github.com/didit-protocol/sdk-dotnet/commit/9f858b9ffa0f43659bcb071dc4aea9ce7b9b78a0))
* **spec:** `GET /v3/phone/network/registrations/{registration_id}/`: operation removed ([9f858b9](https://github.com/didit-protocol/sdk-dotnet/commit/9f858b9ffa0f43659bcb071dc4aea9ce7b9b78a0))
* **spec:** `GET /v3/phone/network/registrations/`: operation removed ([9f858b9](https://github.com/didit-protocol/sdk-dotnet/commit/9f858b9ffa0f43659bcb071dc4aea9ce7b9b78a0))
* **spec:** `GET /v3/phone/sdk-keys/`: operation removed ([9f858b9](https://github.com/didit-protocol/sdk-dotnet/commit/9f858b9ffa0f43659bcb071dc4aea9ce7b9b78a0))
* **spec:** `GET /v3/phone/silent/coverage/`: operation removed ([9f858b9](https://github.com/didit-protocol/sdk-dotnet/commit/9f858b9ffa0f43659bcb071dc4aea9ce7b9b78a0))
* **spec:** `GET /v3/phone/silent/registrations/{registration_id}/`: operation removed ([9f858b9](https://github.com/didit-protocol/sdk-dotnet/commit/9f858b9ffa0f43659bcb071dc4aea9ce7b9b78a0))
* **spec:** `PATCH /v3/phone/factors/{factor_id}/`: operation removed ([9f858b9](https://github.com/didit-protocol/sdk-dotnet/commit/9f858b9ffa0f43659bcb071dc4aea9ce7b9b78a0))
* **spec:** `POST /v3/phone/check/` request `factor_id`: removed ([9f858b9](https://github.com/didit-protocol/sdk-dotnet/commit/9f858b9ffa0f43659bcb071dc4aea9ce7b9b78a0))
* **spec:** `POST /v3/phone/check/` request body: type changed from object|object to object ([9f858b9](https://github.com/didit-protocol/sdk-dotnet/commit/9f858b9ffa0f43659bcb071dc4aea9ce7b9b78a0))
* **spec:** `POST /v3/phone/check/` response `status`: no longer required ([9f858b9](https://github.com/didit-protocol/sdk-dotnet/commit/9f858b9ffa0f43659bcb071dc4aea9ce7b9b78a0))
* **spec:** `POST /v3/phone/check/` response body: type changed from object|object to object ([9f858b9](https://github.com/didit-protocol/sdk-dotnet/commit/9f858b9ffa0f43659bcb071dc4aea9ce7b9b78a0))
* **spec:** `POST /v3/phone/factors/`: operation removed ([9f858b9](https://github.com/didit-protocol/sdk-dotnet/commit/9f858b9ffa0f43659bcb071dc4aea9ce7b9b78a0))
* **spec:** `POST /v3/phone/network/registrations/{registration_id}/test-numbers/`: operation removed ([9f858b9](https://github.com/didit-protocol/sdk-dotnet/commit/9f858b9ffa0f43659bcb071dc4aea9ce7b9b78a0))
* **spec:** `POST /v3/phone/network/registrations/`: operation removed ([9f858b9](https://github.com/didit-protocol/sdk-dotnet/commit/9f858b9ffa0f43659bcb071dc4aea9ce7b9b78a0))
* **spec:** `POST /v3/phone/sdk-keys/{key_id}/rotate/`: operation removed ([9f858b9](https://github.com/didit-protocol/sdk-dotnet/commit/9f858b9ffa0f43659bcb071dc4aea9ce7b9b78a0))
* **spec:** `POST /v3/phone/sdk-keys/`: operation removed ([9f858b9](https://github.com/didit-protocol/sdk-dotnet/commit/9f858b9ffa0f43659bcb071dc4aea9ce7b9b78a0))
* **spec:** `POST /v3/phone/silent/eligibility/`: operation removed ([9f858b9](https://github.com/didit-protocol/sdk-dotnet/commit/9f858b9ffa0f43659bcb071dc4aea9ce7b9b78a0))
* **spec:** `POST /v3/phone/silent/registrations/`: operation removed ([9f858b9](https://github.com/didit-protocol/sdk-dotnet/commit/9f858b9ffa0f43659bcb071dc4aea9ce7b9b78a0))

## [1.43.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.42.0...v1.43.0) (2026-11-23)


### Features

* **spec:** sync API spec 2026-11-23 ([f338664](https://github.com/didit-protocol/sdk-dotnet/commit/f338664f5a514da0b2b4ffa0b2791297c02767f7))

## [1.42.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.41.0...v1.42.0) (2026-11-23)


### Features

* **spec:** sync API spec 2026-11-23 ([de9888f](https://github.com/didit-protocol/sdk-dotnet/commit/de9888f73e3ee271415088cd025f5a45f3e52d5a))


### Dependencies

* Bump the test group with 1 update ([#115](https://github.com/didit-protocol/sdk-dotnet/issues/115)) ([b6cd2eb](https://github.com/didit-protocol/sdk-dotnet/commit/b6cd2ebf836e8242211843c0b27cdbc6e32d8080))

## [1.41.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.40.0...v1.41.0) (2026-11-23)


### Features

* **spec:** sync API spec 2026-11-23 ([b2d3b35](https://github.com/didit-protocol/sdk-dotnet/commit/b2d3b350ab6e63846eaee08d12c12a32d5f3800c))
* **spec:** sync API spec 2026-11-23 ([9e3acb9](https://github.com/didit-protocol/sdk-dotnet/commit/9e3acb98a11f3ffc8acf2b7f6ce9706f82236d69))

## [1.40.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.39.0...v1.40.0) (2026-11-23)


### Features

* **spec:** sync API spec 2026-11-23 ([b4d810f](https://github.com/didit-protocol/sdk-dotnet/commit/b4d810fbf6663526be667325d2c1767c9d3c908d))

## [1.39.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.38.0...v1.39.0) (2026-11-23)


### Features

* **spec:** sync API spec 2026-11-23 ([b7c317f](https://github.com/didit-protocol/sdk-dotnet/commit/b7c317fe394008f0c4dc0d616b7f0dc7792b5831))

## [1.38.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.37.0...v1.38.0) (2026-11-23)


### Features

* **spec:** sync API spec 2026-11-23 ([09dc884](https://github.com/didit-protocol/sdk-dotnet/commit/09dc884520c05bbd7b649e818a08bfa1bf826e41))
* **spec:** sync API spec 2026-11-23 ([61b2d29](https://github.com/didit-protocol/sdk-dotnet/commit/61b2d29f06cfa08f6e9c9c69ce3da3d97df464f2))

## [1.37.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.36.0...v1.37.0) (2026-11-23)


### Features

* **bank:** Bank data operations and typed bank.* webhook events ([#120](https://github.com/didit-protocol/sdk-dotnet/issues/120)) ([f1d153e](https://github.com/didit-protocol/sdk-dotnet/commit/f1d153ed5f52f1abdca20974e16a8c601e567b17))

## [1.36.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.35.0...v1.36.0) (2026-11-22)


### Features

* **spec:** sync API spec 2026-11-22 ([156a6a7](https://github.com/didit-protocol/sdk-dotnet/commit/156a6a7d4be81308a167d96b8b0eaabe291a0b00))

## [1.35.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.34.0...v1.35.0) (2026-11-22)


### Features

* **spec:** sync API spec 2026-11-22 ([17e94b8](https://github.com/didit-protocol/sdk-dotnet/commit/17e94b8fe41f56da2b56894cf103f924a13162a8))

## [1.34.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.33.0...v1.34.0) (2026-11-21)


### Features

* **spec:** sync API spec 2026-11-21 ([c3d33a5](https://github.com/didit-protocol/sdk-dotnet/commit/c3d33a5dc9896d8bbf94b6199a55b6877e74cedc))

## [1.33.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.32.1...v1.33.0) (2026-11-21)


### Features

* **spec:** sync API spec 2026-11-21 ([991772c](https://github.com/didit-protocol/sdk-dotnet/commit/991772cdb4a81fbef2d6fce344188ddae3fde311))

## [1.32.1](https://github.com/didit-protocol/sdk-dotnet/compare/v1.32.0...v1.32.1) (2026-11-21)


### Documentation

* **design:** API key on account_base_url for authentication_setup ([#112](https://github.com/didit-protocol/sdk-dotnet/issues/112)) ([3fcc0d2](https://github.com/didit-protocol/sdk-dotnet/commit/3fcc0d2461e9b19eb87c6314def52abbdd3b5693))

## [1.32.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.31.0...v1.32.0) (2026-11-21)


### Features

* **spec:** sync API spec 2026-11-21 ([03ea0ac](https://github.com/didit-protocol/sdk-dotnet/commit/03ea0ac51d02a323af738516e7ef0f33a39fcf93))

## [1.31.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.30.0...v1.31.0) (2026-11-20)


### Features

* **spec:** sync API spec 2026-11-20 ([cd3b190](https://github.com/didit-protocol/sdk-dotnet/commit/cd3b1905dc3f8fd8f4c456cb13e982ec11e166c5))

## [1.30.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.29.0...v1.30.0) (2026-11-19)


### Features

* **spec:** sync API spec 2026-11-19 ([a1ff852](https://github.com/didit-protocol/sdk-dotnet/commit/a1ff852f04dea538da7bb64cf3a66439cd7a0352))

## [1.29.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.28.0...v1.29.0) (2026-11-19)


### Features

* **spec:** sync API spec 2026-11-19 ([70d0b3d](https://github.com/didit-protocol/sdk-dotnet/commit/70d0b3d3b17e53aa8f6cd711fa1ad46d706fa275))

## [1.28.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.27.0...v1.28.0) (2026-11-18)


### Features

* **spec:** sync API spec 2026-11-18 ([59daacc](https://github.com/didit-protocol/sdk-dotnet/commit/59daacc462e2c38544550bad88755743a4349b5a))

## [1.27.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.26.1...v1.27.0) (2026-11-17)


### Features

* **spec:** sync API spec 2026-11-17 ([f6f3724](https://github.com/didit-protocol/sdk-dotnet/commit/f6f3724c40fb6d605b7b3bb3c2d717e817e5fd81))

## [1.26.1](https://github.com/didit-protocol/sdk-dotnet/compare/v1.26.0...v1.26.1) (2026-11-16)


### Dependencies

* Bump the test group with 1 update ([#83](https://github.com/didit-protocol/sdk-dotnet/issues/83)) ([7d86329](https://github.com/didit-protocol/sdk-dotnet/commit/7d8632902214620232b84d8137dfa16d2e537736))

## [1.26.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.25.1...v1.26.0) (2026-11-16)


### Features

* **spec:** sync API spec 2026-11-16 ([1520325](https://github.com/didit-protocol/sdk-dotnet/commit/152032597d0ac06f37175996c05eef3ad8d03760))

## [1.25.1](https://github.com/didit-protocol/sdk-dotnet/compare/v1.25.0...v1.25.1) (2026-11-14)


### Bug Fixes

* an idempotency key neither starts nor ends with a space ([#88](https://github.com/didit-protocol/sdk-dotnet/issues/88)) ([06dd6e9](https://github.com/didit-protocol/sdk-dotnet/commit/06dd6e9ea23e6dce1d540f59bd6ce557652903b7))

## [1.25.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.24.0...v1.25.0) (2026-11-14)


### Features

* **spec:** sync API spec 2026-11-14 ([e24e5cb](https://github.com/didit-protocol/sdk-dotnet/commit/e24e5cb85cea560b32c3a5b0987f6d7a6b51cdb6))


### Bug Fixes

* refuse an idempotency key that is not printable ASCII before any request ([#85](https://github.com/didit-protocol/sdk-dotnet/issues/85)) ([9a95528](https://github.com/didit-protocol/sdk-dotnet/commit/9a95528a43413ed19b2efddb1260ba4164990410))

## [1.24.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.23.0...v1.24.0) (2026-11-14)


### Features

* per-request idempotency key ([#66](https://github.com/didit-protocol/sdk-dotnet/issues/66)) ([39479d9](https://github.com/didit-protocol/sdk-dotnet/commit/39479d9bd3e134f141e0c64533f8b090c3803225))

## [1.23.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.22.0...v1.23.0) (2026-11-14)


### Features

* **spec:** sync API spec 2026-11-14 ([e268d53](https://github.com/didit-protocol/sdk-dotnet/commit/e268d53b361742225aa182f82193e82aae11ea41))

## [1.22.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.21.0...v1.22.0) (2026-11-14)


### Features

* **spec:** sync API spec 2026-11-14 ([987fdf9](https://github.com/didit-protocol/sdk-dotnet/commit/987fdf98889b0774bef13bef256f18ddc1f7b745))

## [1.21.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.20.0...v1.21.0) (2026-11-14)


### Features

* **spec:** sync API spec 2026-11-14 ([aebba53](https://github.com/didit-protocol/sdk-dotnet/commit/aebba5380ba505c06cad5df3be3f1ba289c87f7a))

## [1.20.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.19.0...v1.20.0) (2026-11-14)


### Features

* **spec:** sync API spec 2026-11-14 ([124aa81](https://github.com/didit-protocol/sdk-dotnet/commit/124aa81a8c0e830d6412af85f3e6431106d594b8))

## [1.19.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.18.0...v1.19.0) (2026-11-14)


### Features

* **spec:** sync API spec 2026-11-14 ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))


### API changes that can break typed code

* **spec:** `GET /v3/travel-rule/networks/` response `networks.gtr.connected`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/networks/` response `networks.gtr.platform_available`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/networks/` response `networks.gtr.reason`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/networks/` response `networks.gtr.routed_30d`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/networks/` response `networks.gtr.state`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/networks/` response `networks.gtr.vasps_reachable`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/networks/` response `networks.sygna.connected`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/networks/` response `networks.sygna.platform_available`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/networks/` response `networks.sygna.reason`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/networks/` response `networks.sygna.routed_30d`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/networks/` response `networks.sygna.state`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/networks/` response `networks.sygna.vasps_reachable`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/networks/` response `networks.trust.connected`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/networks/` response `networks.trust.platform_available`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/networks/` response `networks.trust.reason`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/networks/` response `networks.trust.routed_30d`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/networks/` response `networks.trust.state`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/networks/` response `networks.trust.vasps_reachable`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/networks/` response `networks.verifyvasp.connected`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/networks/` response `networks.verifyvasp.platform_available`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/networks/` response `networks.verifyvasp.reason`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/networks/` response `networks.verifyvasp.routed_30d`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/networks/` response `networks.verifyvasp.state`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/networks/` response `networks.verifyvasp.vasps_reachable`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/settings/` response `networks.gtr.connected`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/settings/` response `networks.gtr.platform_available`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/settings/` response `networks.gtr.reason`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/settings/` response `networks.gtr.routed_30d`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/settings/` response `networks.gtr.state`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/settings/` response `networks.gtr.vasps_reachable`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/settings/` response `networks.sygna.connected`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/settings/` response `networks.sygna.platform_available`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/settings/` response `networks.sygna.reason`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/settings/` response `networks.sygna.routed_30d`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/settings/` response `networks.sygna.state`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/settings/` response `networks.sygna.vasps_reachable`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/settings/` response `networks.trust.connected`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/settings/` response `networks.trust.platform_available`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/settings/` response `networks.trust.reason`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/settings/` response `networks.trust.routed_30d`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/settings/` response `networks.trust.state`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/settings/` response `networks.trust.vasps_reachable`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/settings/` response `networks.verifyvasp.connected`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/settings/` response `networks.verifyvasp.platform_available`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/settings/` response `networks.verifyvasp.reason`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/settings/` response `networks.verifyvasp.routed_30d`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/settings/` response `networks.verifyvasp.state`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/settings/` response `networks.verifyvasp.vasps_reachable`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/workspace/` response `settings.networks.gtr.connected`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/workspace/` response `settings.networks.gtr.platform_available`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/workspace/` response `settings.networks.gtr.reason`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/workspace/` response `settings.networks.gtr.routed_30d`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/workspace/` response `settings.networks.gtr.state`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/workspace/` response `settings.networks.gtr.vasps_reachable`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/workspace/` response `settings.networks.sygna.connected`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/workspace/` response `settings.networks.sygna.platform_available`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/workspace/` response `settings.networks.sygna.reason`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/workspace/` response `settings.networks.sygna.routed_30d`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/workspace/` response `settings.networks.sygna.state`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/workspace/` response `settings.networks.sygna.vasps_reachable`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/workspace/` response `settings.networks.trust.connected`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/workspace/` response `settings.networks.trust.platform_available`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/workspace/` response `settings.networks.trust.reason`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/workspace/` response `settings.networks.trust.routed_30d`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/workspace/` response `settings.networks.trust.state`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/workspace/` response `settings.networks.trust.vasps_reachable`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/workspace/` response `settings.networks.verifyvasp.connected`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/workspace/` response `settings.networks.verifyvasp.platform_available`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/workspace/` response `settings.networks.verifyvasp.reason`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/workspace/` response `settings.networks.verifyvasp.routed_30d`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/workspace/` response `settings.networks.verifyvasp.state`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `GET /v3/travel-rule/workspace/` response `settings.networks.verifyvasp.vasps_reachable`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/billing/` response `settings.networks.gtr.connected`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/billing/` response `settings.networks.gtr.platform_available`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/billing/` response `settings.networks.gtr.reason`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/billing/` response `settings.networks.gtr.routed_30d`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/billing/` response `settings.networks.gtr.state`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/billing/` response `settings.networks.gtr.vasps_reachable`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/billing/` response `settings.networks.sygna.connected`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/billing/` response `settings.networks.sygna.platform_available`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/billing/` response `settings.networks.sygna.reason`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/billing/` response `settings.networks.sygna.routed_30d`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/billing/` response `settings.networks.sygna.state`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/billing/` response `settings.networks.sygna.vasps_reachable`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/billing/` response `settings.networks.trust.connected`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/billing/` response `settings.networks.trust.platform_available`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/billing/` response `settings.networks.trust.reason`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/billing/` response `settings.networks.trust.routed_30d`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/billing/` response `settings.networks.trust.state`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/billing/` response `settings.networks.trust.vasps_reachable`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/billing/` response `settings.networks.verifyvasp.connected`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/billing/` response `settings.networks.verifyvasp.platform_available`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/billing/` response `settings.networks.verifyvasp.reason`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/billing/` response `settings.networks.verifyvasp.routed_30d`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/billing/` response `settings.networks.verifyvasp.state`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/billing/` response `settings.networks.verifyvasp.vasps_reachable`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/claim/` response `settings.networks.gtr.connected`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/claim/` response `settings.networks.gtr.platform_available`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/claim/` response `settings.networks.gtr.reason`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/claim/` response `settings.networks.gtr.routed_30d`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/claim/` response `settings.networks.gtr.state`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/claim/` response `settings.networks.gtr.vasps_reachable`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/claim/` response `settings.networks.sygna.connected`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/claim/` response `settings.networks.sygna.platform_available`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/claim/` response `settings.networks.sygna.reason`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/claim/` response `settings.networks.sygna.routed_30d`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/claim/` response `settings.networks.sygna.state`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/claim/` response `settings.networks.sygna.vasps_reachable`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/claim/` response `settings.networks.trust.connected`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/claim/` response `settings.networks.trust.platform_available`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/claim/` response `settings.networks.trust.reason`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/claim/` response `settings.networks.trust.routed_30d`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/claim/` response `settings.networks.trust.state`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/claim/` response `settings.networks.trust.vasps_reachable`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/claim/` response `settings.networks.verifyvasp.connected`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/claim/` response `settings.networks.verifyvasp.platform_available`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/claim/` response `settings.networks.verifyvasp.reason`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/claim/` response `settings.networks.verifyvasp.routed_30d`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/claim/` response `settings.networks.verifyvasp.state`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/claim/` response `settings.networks.verifyvasp.vasps_reachable`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/domain/confirm/` response `settings.networks.gtr.connected`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/domain/confirm/` response `settings.networks.gtr.platform_available`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/domain/confirm/` response `settings.networks.gtr.reason`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/domain/confirm/` response `settings.networks.gtr.routed_30d`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/domain/confirm/` response `settings.networks.gtr.state`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/domain/confirm/` response `settings.networks.gtr.vasps_reachable`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/domain/confirm/` response `settings.networks.sygna.connected`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/domain/confirm/` response `settings.networks.sygna.platform_available`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/domain/confirm/` response `settings.networks.sygna.reason`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/domain/confirm/` response `settings.networks.sygna.routed_30d`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/domain/confirm/` response `settings.networks.sygna.state`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/domain/confirm/` response `settings.networks.sygna.vasps_reachable`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/domain/confirm/` response `settings.networks.trust.connected`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/domain/confirm/` response `settings.networks.trust.platform_available`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/domain/confirm/` response `settings.networks.trust.reason`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/domain/confirm/` response `settings.networks.trust.routed_30d`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/domain/confirm/` response `settings.networks.trust.state`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/domain/confirm/` response `settings.networks.trust.vasps_reachable`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/domain/confirm/` response `settings.networks.verifyvasp.connected`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/domain/confirm/` response `settings.networks.verifyvasp.platform_available`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/domain/confirm/` response `settings.networks.verifyvasp.reason`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/domain/confirm/` response `settings.networks.verifyvasp.routed_30d`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/domain/confirm/` response `settings.networks.verifyvasp.state`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/domain/confirm/` response `settings.networks.verifyvasp.vasps_reachable`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/domain/dns/` response `settings.networks.gtr.connected`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/domain/dns/` response `settings.networks.gtr.platform_available`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/domain/dns/` response `settings.networks.gtr.reason`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/domain/dns/` response `settings.networks.gtr.routed_30d`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/domain/dns/` response `settings.networks.gtr.state`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/domain/dns/` response `settings.networks.gtr.vasps_reachable`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/domain/dns/` response `settings.networks.sygna.connected`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/domain/dns/` response `settings.networks.sygna.platform_available`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/domain/dns/` response `settings.networks.sygna.reason`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/domain/dns/` response `settings.networks.sygna.routed_30d`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/domain/dns/` response `settings.networks.sygna.state`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/domain/dns/` response `settings.networks.sygna.vasps_reachable`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/domain/dns/` response `settings.networks.trust.connected`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/domain/dns/` response `settings.networks.trust.platform_available`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/domain/dns/` response `settings.networks.trust.reason`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/domain/dns/` response `settings.networks.trust.routed_30d`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/domain/dns/` response `settings.networks.trust.state`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/domain/dns/` response `settings.networks.trust.vasps_reachable`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/domain/dns/` response `settings.networks.verifyvasp.connected`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/domain/dns/` response `settings.networks.verifyvasp.platform_available`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/domain/dns/` response `settings.networks.verifyvasp.reason`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/domain/dns/` response `settings.networks.verifyvasp.routed_30d`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/domain/dns/` response `settings.networks.verifyvasp.state`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `POST /v3/travel-rule/workspace/domain/dns/` response `settings.networks.verifyvasp.vasps_reachable`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `PUT /v3/travel-rule/settings/` response `networks.gtr.connected`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `PUT /v3/travel-rule/settings/` response `networks.gtr.platform_available`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `PUT /v3/travel-rule/settings/` response `networks.gtr.reason`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `PUT /v3/travel-rule/settings/` response `networks.gtr.routed_30d`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `PUT /v3/travel-rule/settings/` response `networks.gtr.state`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `PUT /v3/travel-rule/settings/` response `networks.gtr.vasps_reachable`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `PUT /v3/travel-rule/settings/` response `networks.sygna.connected`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `PUT /v3/travel-rule/settings/` response `networks.sygna.platform_available`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `PUT /v3/travel-rule/settings/` response `networks.sygna.reason`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `PUT /v3/travel-rule/settings/` response `networks.sygna.routed_30d`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `PUT /v3/travel-rule/settings/` response `networks.sygna.state`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `PUT /v3/travel-rule/settings/` response `networks.sygna.vasps_reachable`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `PUT /v3/travel-rule/settings/` response `networks.trust.connected`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `PUT /v3/travel-rule/settings/` response `networks.trust.platform_available`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `PUT /v3/travel-rule/settings/` response `networks.trust.reason`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `PUT /v3/travel-rule/settings/` response `networks.trust.routed_30d`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `PUT /v3/travel-rule/settings/` response `networks.trust.state`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `PUT /v3/travel-rule/settings/` response `networks.trust.vasps_reachable`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `PUT /v3/travel-rule/settings/` response `networks.verifyvasp.connected`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `PUT /v3/travel-rule/settings/` response `networks.verifyvasp.platform_available`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `PUT /v3/travel-rule/settings/` response `networks.verifyvasp.reason`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `PUT /v3/travel-rule/settings/` response `networks.verifyvasp.routed_30d`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `PUT /v3/travel-rule/settings/` response `networks.verifyvasp.state`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))
* **spec:** `PUT /v3/travel-rule/settings/` response `networks.verifyvasp.vasps_reachable`: can now be null ([11c6a35](https://github.com/didit-protocol/sdk-dotnet/commit/11c6a35437e368051c7b418f0435a7efebf2bf82))

## [1.18.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.17.0...v1.18.0) (2026-11-13)


### Features

* **spec:** sync API spec 2026-11-13 ([f7ec355](https://github.com/didit-protocol/sdk-dotnet/commit/f7ec3559cf9a1fc0201a21b6bbfbf24a3e0e25ee))

## [1.17.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.16.0...v1.17.0) (2026-11-13)


### Features

* **spec:** sync API spec 2026-11-13 ([381d3d9](https://github.com/didit-protocol/sdk-dotnet/commit/381d3d96711242ea67a182617665e0925f75e46c))

## [1.16.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.15.0...v1.16.0) (2026-11-12)


### Features

* **spec:** sync API spec 2026-11-12 ([7616a1c](https://github.com/didit-protocol/sdk-dotnet/commit/7616a1c326c6ae4de7f7057a5228ee6081796803))

## [1.15.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.14.2...v1.15.0) (2026-11-12)


### Features

* **spec:** sync API spec 2026-11-12 ([ac5c29a](https://github.com/didit-protocol/sdk-dotnet/commit/ac5c29aeaaeba9315df99f220f75fc32fdd614c8))

## [1.14.2](https://github.com/didit-protocol/sdk-dotnet/compare/v1.14.1...v1.14.2) (2026-11-12)


### Bug Fixes

* **authentication:** a failure to encode a consent request has a fixed message ([ca9b5dd](https://github.com/didit-protocol/sdk-dotnet/commit/ca9b5dd6b2146717abedde58c2641a7efb5105a6))
* **authentication:** a malformed 2xx consent error keeps no parser exception as its cause ([89b4d24](https://github.com/didit-protocol/sdk-dotnet/commit/89b4d2484f78730feaa333e3ba08d276acaadbc9))
* **authentication:** read consent secrets from the bytes that were sent ([13b39fb](https://github.com/didit-protocol/sdk-dotnet/commit/13b39fbe44bf2844cb660caa82ae96d1b758073f))
* **authentication:** redact the parsed agent-consent response structurally ([497d86b](https://github.com/didit-protocol/sdk-dotnet/commit/497d86b0c7478f6969aac2ce91bfe969658c88b3))
* **authentication:** redact the parsed agent-consent response, not its raw text ([32085e6](https://github.com/didit-protocol/sdk-dotnet/commit/32085e6fee65b5ad95ef06930b125b73d43520b2))
* **authentication:** sanitize the whole consent response once on receipt; deep bodies are not JSON ([f750a75](https://github.com/didit-protocol/sdk-dotnet/commit/f750a758d2425977e4e1af234af044e645662055))
* **authentication:** successful consent responses reach the caller unchanged; fold header-name case ([873b462](https://github.com/didit-protocol/sdk-dotnet/commit/873b462ca9006a50e97ad48cd03618aee65d3061))
* **authentication:** the approval-options call encodes through the same fixed-message wrapper ([ef8e88e](https://github.com/didit-protocol/sdk-dotnet/commit/ef8e88eec7c7c5a5341d73b89216be4b8aff6350))
* **authentication:** treat only assertion strings of 16+ characters as secrets, read from the wire JSON ([cf1a34a](https://github.com/didit-protocol/sdk-dotnet/commit/cf1a34a0178636c141337ecd27420104367acfd5))
* **authentication:** withhold transport exceptions, redact empty bodies, reason phrase and request id, keep safe key names ([c31380e](https://github.com/didit-protocol/sdk-dotnet/commit/c31380e57f99a1273689413b75460a839eabd289))


### Documentation

* **authentication:** cite why the secret length minimum is 16 ([e3ed1ea](https://github.com/didit-protocol/sdk-dotnet/commit/e3ed1ea9ad781a234e9cdfa2362bd18018bc29ee))

## [1.14.1](https://github.com/didit-protocol/sdk-dotnet/compare/v1.14.0...v1.14.1) (2026-11-11)


### Bug Fixes

* **authentication:** redact every string of the consent assertion from errors ([c1cb8ec](https://github.com/didit-protocol/sdk-dotnet/commit/c1cb8ec50b13a313821cd7d7185b3dab6a5c408b))

## [1.14.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.13.0...v1.14.0) (2026-11-11)


### Features

* **spec:** sync API spec 2026-11-11 ([073ba9c](https://github.com/didit-protocol/sdk-dotnet/commit/073ba9c7e2956c56f47b9fd32d9b60ad526d3a42))


### API changes that can break typed code

* **spec:** `POST /v3/organization/{organization_id}/application/{application_id}/cases/` request `links[].entity_type`: now required ([073ba9c](https://github.com/didit-protocol/sdk-dotnet/commit/073ba9c7e2956c56f47b9fd32d9b60ad526d3a42))
* **spec:** `POST /v3/organization/{organization_id}/application/{application_id}/cases/` request `links[].entity_uuid`: now required ([073ba9c](https://github.com/didit-protocol/sdk-dotnet/commit/073ba9c7e2956c56f47b9fd32d9b60ad526d3a42))
* **spec:** `POST /v3/organization/{organization_id}/application/{application_id}/cases/blueprints/{blueprint_uuid}/publish/` response `content_config`: type changed from any to object ([073ba9c](https://github.com/didit-protocol/sdk-dotnet/commit/073ba9c7e2956c56f47b9fd32d9b60ad526d3a42))

## [1.13.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.12.0...v1.13.0) (2026-11-11)


### Features

* **spec:** sync API spec 2026-11-11 ([364bb2c](https://github.com/didit-protocol/sdk-dotnet/commit/364bb2c26457b570920752e20b0b54bc3f92d647))

## [1.12.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.11.0...v1.12.0) (2026-11-11)


### Features

* **spec:** sync API spec 2026-11-11 ([ea61297](https://github.com/didit-protocol/sdk-dotnet/commit/ea61297830829d165e8e5f58ff2587766ccc6975))

## [1.11.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.10.0...v1.11.0) (2026-11-11)


### Features

* **spec:** sync API spec 2026-11-11 ([dd09c57](https://github.com/didit-protocol/sdk-dotnet/commit/dd09c57a0e0367caa607c0e7dddc59b1fcd1c67a))
* **spec:** sync API spec 2026-11-11 ([98aaeab](https://github.com/didit-protocol/sdk-dotnet/commit/98aaeab8a4809bee89836fb76565a45d1a61ada9))
* **spec:** sync API spec 2026-11-11 ([de96d57](https://github.com/didit-protocol/sdk-dotnet/commit/de96d573aea9bc3dfceb550dd1247acd01cee476))
* **spec:** sync API spec 2026-11-11 ([03d0d92](https://github.com/didit-protocol/sdk-dotnet/commit/03d0d9206522fa08e9e27131d4f73897553e7dd5))
* **spec:** sync API spec 2026-11-11 ([862da6b](https://github.com/didit-protocol/sdk-dotnet/commit/862da6b8bf89a4000962c2a4327e743b27789793))
* **spec:** sync API spec 2026-11-11 ([5a6301c](https://github.com/didit-protocol/sdk-dotnet/commit/5a6301cf92774236868e5bb6e5bb6191e9b24d43))
* **spec:** sync API spec 2026-11-11 ([7e62785](https://github.com/didit-protocol/sdk-dotnet/commit/7e62785000e7edcab8c740a0e9149394feb50e3d))

## [1.10.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.9.0...v1.10.0) (2026-11-11)


### Features

* **spec:** sync API spec 2026-11-10 ([4a37c0b](https://github.com/didit-protocol/sdk-dotnet/commit/4a37c0ba3fc36525982e109b627addadadb1effa))
* **spec:** sync API spec 2026-11-11 ([27dfd60](https://github.com/didit-protocol/sdk-dotnet/commit/27dfd60b33f753facfb56eaee8eec0a7a3aa5259))

## [1.9.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.8.0...v1.9.0) (2026-11-10)


### Features

* **spec:** sync API spec 2026-11-10 ([762a7c2](https://github.com/didit-protocol/sdk-dotnet/commit/762a7c2e42f23662db1707fa28ab3b51d9aabe27))

## [1.8.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.7.0...v1.8.0) (2026-11-10)


### Features

* **spec:** sync API spec 2026-11-10 ([8fc5020](https://github.com/didit-protocol/sdk-dotnet/commit/8fc5020c46e027ef2c893819037875ab9a30d40f))

## [1.7.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.6.0...v1.7.0) (2026-11-10)


### Features

* **spec:** sync API spec 2026-11-10 ([4a7538e](https://github.com/didit-protocol/sdk-dotnet/commit/4a7538e80bafe6d11c476b52e65998e42b823a2c))

## [1.6.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.5.0...v1.6.0) (2026-11-10)


### Features

* **spec:** sync API spec 2026-11-10 ([50818ed](https://github.com/didit-protocol/sdk-dotnet/commit/50818ed15f0c2e111490ca34992210b9b9f6083a))

## [1.5.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.4.0...v1.5.0) (2026-11-10)


### Features

* **spec:** sync API spec 2026-11-10 ([677706f](https://github.com/didit-protocol/sdk-dotnet/commit/677706f7ff996a046161859861b9ab2ab13405e6))

## [1.4.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.3.1...v1.4.0) (2026-11-09)


### Features

* **spec:** sync API spec 2026-11-09 ([13b4a15](https://github.com/didit-protocol/sdk-dotnet/commit/13b4a15322a6a511740ee2cbe10222597a42cd4d))

## [1.3.1](https://github.com/didit-protocol/sdk-dotnet/compare/v1.3.0...v1.3.1) (2026-11-08)


### Documentation

* DESIGN.md, CLAUDE.md and AGENTS.md describe the automatic merge and publish ([#30](https://github.com/didit-protocol/sdk-dotnet/issues/30)) ([908f0e9](https://github.com/didit-protocol/sdk-dotnet/commit/908f0e938bb112efea4f50b60759bcbf77e08d5f))

## [1.3.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.2.0...v1.3.0) (2026-11-07)


### Features

* **spec:** sync API spec 2026-11-07 ([9a09ad9](https://github.com/didit-protocol/sdk-dotnet/commit/9a09ad9a176a2c062b6dafdbd63f04b7ce63a40e))

## [1.2.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.1.0...v1.2.0) (2026-11-07)


### Features

* **spec:** sync API spec 2026-11-07 ([b1eb48e](https://github.com/didit-protocol/sdk-dotnet/commit/b1eb48e27d74e1d45f2059ab94a762f14b8a7846))

## [1.1.0](https://github.com/didit-protocol/sdk-dotnet/compare/v1.0.1...v1.1.0) (2026-11-05)


### Features

* **spec:** sync API spec 2026-11-05 (application data location) ([1615188](https://github.com/didit-protocol/sdk-dotnet/commit/1615188055e0c03627158416b26d1d0b75cea669))

## [1.0.1](https://github.com/didit-protocol/sdk-dotnet/compare/v1.0.0...v1.0.1) (2026-10-29)


### chore

* release 1.0.1 ([bcbb74d](https://github.com/didit-protocol/sdk-dotnet/commit/bcbb74df84981e3dd992942ed338eb865bbb654d))


### Documentation

* **release:** releases publish straight from the repository ([#12](https://github.com/didit-protocol/sdk-dotnet/issues/12)) ([9615f4a](https://github.com/didit-protocol/sdk-dotnet/commit/9615f4a7e66c54529b1d618f43c05c3b3a35ec82))

## [1.0.0](https://github.com/didit-protocol/sdk-dotnet/compare/v0.1.0...v1.0.0) (2026-10-29)


### ⚠ BREAKING CHANGES

* **spec:** the API spec sync changes the SDK surface (nullable fields, removed fields, account.organizations.list returns a page, the session decision response is the SessionDecision component).

### chore

* release 1.0.0 ([dad0df1](https://github.com/didit-protocol/sdk-dotnet/commit/dad0df11935accc7ea57566d04ef3b1a39a086a7))


### Features

* add bank.account_check (POST /v3/bank/account-check/) and bank_verifications on the decision ([7514537](https://github.com/didit-protocol/sdk-dotnet/commit/751453719bfb6ef38ea3de6d32345beac1ebbf24))
* **spec:** sync API spec 2026-10-23 ([#4](https://github.com/didit-protocol/sdk-dotnet/issues/4)) ([e30816d](https://github.com/didit-protocol/sdk-dotnet/commit/e30816d6852c88b4389a8c3762b938662e5e858f))
* **spec:** sync API spec 2026-10-27 ([#9](https://github.com/didit-protocol/sdk-dotnet/issues/9)) ([a520656](https://github.com/didit-protocol/sdk-dotnet/commit/a5206569c03f854d5d95d443a9ca52b2eab8a5f7))


### Dependencies

* Bump the test group with 2 updates ([#2](https://github.com/didit-protocol/sdk-dotnet/issues/2)) ([300b1c8](https://github.com/didit-protocol/sdk-dotnet/commit/300b1c8ecc2550d02799f056a04dc6e9dcde4826))
