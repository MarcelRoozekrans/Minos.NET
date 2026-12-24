# Changelog

## [2.1.7](https://github.com/MarcelRoozekrans/Minos.NET/compare/v2.1.6...v2.1.7) (2026-12-24)


### Dependencies

* update dependency zeroalloc.validation to 3.2.0 ([#471](https://github.com/MarcelRoozekrans/Minos.NET/issues/471)) ([6379995](https://github.com/MarcelRoozekrans/Minos.NET/commit/637999585969d770771998fe44788de85dc1a3ef))

## [2.1.6](https://github.com/MarcelRoozekrans/Minos.NET/compare/v2.1.5...v2.1.6) (2026-12-19)


### Dependencies

* update zeroalloc shipped dependencies to 4.0.3 ([#463](https://github.com/MarcelRoozekrans/Minos.NET/issues/463)) ([9e2b773](https://github.com/MarcelRoozekrans/Minos.NET/commit/9e2b773d4be4435ef8dd838a235105ed9c7d6aee))

## [2.1.5](https://github.com/MarcelRoozekrans/Minos.NET/compare/v2.1.4...v2.1.5) (2026-12-15)


### Dependencies

* update dependency zeroalloc.validation to 3.0.2 ([#449](https://github.com/MarcelRoozekrans/Minos.NET/issues/449)) ([54c1a3e](https://github.com/MarcelRoozekrans/Minos.NET/commit/54c1a3ee99725801190dee63d09cb020184e51ed))

## [2.1.4](https://github.com/MarcelRoozekrans/Minos.NET/compare/v2.1.3...v2.1.4) (2026-12-12)


### Bug Fixes

* **deps:** split .NET runtime packages per target framework ([46eb697](https://github.com/MarcelRoozekrans/Minos.NET/commit/46eb69757260e6f4ae24a91c09f209915e52f0e0))

## [2.1.3](https://github.com/MarcelRoozekrans/Minos.NET/compare/v2.1.2...v2.1.3) (2026-12-12)


### Bug Fixes

* **recording:** record a shadow that faults on its own timeout as Timeout ([7ddeba2](https://github.com/MarcelRoozekrans/Minos.NET/commit/7ddeba2d457da0ca5219886f04e9c04bbadafe76)), closes [#382](https://github.com/MarcelRoozekrans/Minos.NET/issues/382)


### Dependencies

* move ZeroAlloc.Telemetry to 2.0.1 ([110008e](https://github.com/MarcelRoozekrans/Minos.NET/commit/110008ebc2d646cc9399af3120410ef4e9c04634))

## [2.1.2](https://github.com/MarcelRoozekrans/Minos.NET/compare/v2.1.1...v2.1.2) (2026-12-12)


### Dependencies

* move every Microsoft package to v11 together ([0ec4efa](https://github.com/MarcelRoozekrans/Minos.NET/commit/0ec4efaebe53b255061cf0dfbf2f02a51f148e20))

## [2.1.1](https://github.com/MarcelRoozekrans/Minos.NET/compare/v2.1.0...v2.1.1) (2026-12-12)


### Dependencies

* update zeroalloc shipped dependencies (major) ([#395](https://github.com/MarcelRoozekrans/Minos.NET/issues/395)) ([2647d57](https://github.com/MarcelRoozekrans/Minos.NET/commit/2647d57debafdbee813bdfc28fcf3eced5d2c087))

## [2.1.0](https://github.com/MarcelRoozekrans/Minos.NET/compare/v2.0.0...v2.1.0) (2026-12-11)


### Features

* ship Minos.NET.Extensions.AI.Decisions as a beta, built against Microsoft.Extensions.AI.Abstractions 11.1.0 ([7446289](https://github.com/MarcelRoozekrans/Minos.NET/commit/7446289357d522e4a513d01d6aa968195bfb2d55))


### Dependencies

* Minos.NET.Extensions.AI depends on Microsoft.Extensions.AI.Abstractions 11.1.0 and OpenAI 2.15.0 ([7446289](https://github.com/MarcelRoozekrans/Minos.NET/commit/7446289357d522e4a513d01d6aa968195bfb2d55))

## [2.0.0](https://github.com/MarcelRoozekrans/Minos.NET/compare/v1.13.2...v2.0.0) (2026-11-25)


### ⚠ BREAKING CHANGES

* **evaluation:** DatasetRunException.PartialResults is now nullable. Code that read it without a check, such as ex.PartialResults.Items, no longer compiles cleanly with nullable reference types on. Migrate by null-checking it first: if ex.PartialResults is not null, use it. The runner never throws the exception without results.

### Features

* **evaluation:** give DatasetRunException the standard constructors and a nullable PartialResults ([#396](https://github.com/MarcelRoozekrans/Minos.NET/issues/396)) ([b95aa3f](https://github.com/MarcelRoozekrans/Minos.NET/commit/b95aa3ffd6433fcd7cabd8648bff572896d11428))

## [1.13.2](https://github.com/MarcelRoozekrans/Minos.NET/compare/v1.13.1...v1.13.2) (2026-11-17)


### Bug Fixes

* embed PDBs so Go to Definition shows the package source ([34acf28](https://github.com/MarcelRoozekrans/Minos.NET/commit/34acf287bd5e4b33eb84f9ed9cb7c5dce9fcdca9))

## [1.13.1](https://github.com/MarcelRoozekrans/Minos.NET/compare/v1.13.0...v1.13.1) (2026-11-12)


### Bug Fixes

* restore green CI on net11 (advisory pin, decisions analyzers, aot-smoke guard) ([#367](https://github.com/MarcelRoozekrans/Minos.NET/issues/367)) ([b25441a](https://github.com/MarcelRoozekrans/Minos.NET/commit/b25441aa10f5acd79c1f117c4e1c148f030bdde7))

## [1.13.0](https://github.com/MarcelRoozekrans/Minos.NET/compare/v1.12.0...v1.13.0) (2026-11-11)


### Features

* add net11.0 target ([20ee9e4](https://github.com/MarcelRoozekrans/Minos.NET/commit/20ee9e412a7e546db819d1437e2d4a9ce2df39ae))

## [1.12.0](https://github.com/MarcelRoozekrans/Minos.NET/compare/v1.11.2...v1.12.0) (2026-11-07)


### Features

* add Microsoft.Extensions.AI decision adapters, unpublished ([41402b3](https://github.com/MarcelRoozekrans/Minos.NET/commit/41402b36dd372cea80928d38f4888e63a20f5cf7))


### Documentation

* list the gaps in the upstream decision abstraction ([91986d4](https://github.com/MarcelRoozekrans/Minos.NET/commit/91986d472923060e5d79e9565485e6c5e9f0134b))
* map the Minos decision types to Microsoft.Extensions.AI ([91986d4](https://github.com/MarcelRoozekrans/Minos.NET/commit/91986d472923060e5d79e9565485e6c5e9f0134b))
* park the publish tasks of phase 11.3 for unattended runs ([#347](https://github.com/MarcelRoozekrans/Minos.NET/issues/347)) ([1516dc8](https://github.com/MarcelRoozekrans/Minos.NET/commit/1516dc88007fd9ec73db42e7d43dd0a8f5ea47bb))
* **plan:** groom milestone 11, phases 11.1 to 11.3 ([#345](https://github.com/MarcelRoozekrans/Minos.NET/issues/345)) ([506e345](https://github.com/MarcelRoozekrans/Minos.NET/commit/506e345d0a8f85d13cf607bc79b7ba93b69ebaa8))

## [1.11.2](https://github.com/MarcelRoozekrans/Minos.NET/compare/v1.11.1...v1.11.2) (2026-11-07)


### Documentation

* add the Escalation guide with a concept page and five recipes ([5f2847a](https://github.com/MarcelRoozekrans/Minos.NET/commit/5f2847a2e51cdc7df2fcadc9248f6cfed9e79fde))
* draft the dotnet/extensions decision proposal ([5f2847a](https://github.com/MarcelRoozekrans/Minos.NET/commit/5f2847a2e51cdc7df2fcadc9248f6cfed9e79fde))

## [1.11.1](https://github.com/MarcelRoozekrans/Minos.NET/compare/v1.11.0...v1.11.1) (2026-11-06)


### Documentation

* **samples:** add the first triage report, banking77 ([36ad9fa](https://github.com/MarcelRoozekrans/Minos.NET/commit/36ad9fae1c981afaeb36feea7435dc2afeffafc2))


### Dependencies

* update zeroalloc shipped dependencies to 3.7.0 ([#338](https://github.com/MarcelRoozekrans/Minos.NET/issues/338)) ([638d984](https://github.com/MarcelRoozekrans/Minos.NET/commit/638d9840d62f45b42e3cc0d6f4dbe4ac2f411c08))

## [1.11.0](https://github.com/MarcelRoozekrans/Minos.NET/compare/v1.10.0...v1.11.0) (2026-11-06)


### Features

* **samples:** add a --budget-seconds option to the triage sample ([240353f](https://github.com/MarcelRoozekrans/Minos.NET/commit/240353f676fca970c634750b43740ebd2cabc3e8))


### Documentation

* **samples:** document the triage budget option ([240353f](https://github.com/MarcelRoozekrans/Minos.NET/commit/240353f676fca970c634750b43740ebd2cabc3e8))

## [1.10.0](https://github.com/MarcelRoozekrans/Minos.NET/compare/v1.9.0...v1.10.0) (2026-11-05)


### Features

* **caching:** keep call statuses and FellBack routes in cached decisions ([9bcc8ad](https://github.com/MarcelRoozekrans/Minos.NET/commit/9bcc8add82b02d3c6e3018b1847ba358399e6101))
* **caching:** keep the escalation path in cached decisions ([acc5f39](https://github.com/MarcelRoozekrans/Minos.NET/commit/acc5f397fe91dbd9a75c356d61a61c673c15fe71))
* **core:** add CallStatus and DecisionCall.Status and ErrorKind, so a path shows how each call ended ([9bcc8ad](https://github.com/MarcelRoozekrans/Minos.NET/commit/9bcc8add82b02d3c6e3018b1847ba358399e6101))
* **core:** add DecisionRequest.Deadline for routing stages ([acc5f39](https://github.com/MarcelRoozekrans/Minos.NET/commit/acc5f397fe91dbd9a75c356d61a61c673c15fe71))
* **core:** add DecisionResponse.Path and As&lt;T&gt; so callers can see which client answered each question ([acc5f39](https://github.com/MarcelRoozekrans/Minos.NET/commit/acc5f397fe91dbd9a75c356d61a61c673c15fe71))
* **core:** escalate unsure questions to a stronger client with UseEscalation ([acc5f39](https://github.com/MarcelRoozekrans/Minos.NET/commit/acc5f397fe91dbd9a75c356d61a61c673c15fe71))
* **core:** escalation keeps an inner fallback path as one flat path and marks failed and skipped target calls ([9bcc8ad](https://github.com/MarcelRoozekrans/Minos.NET/commit/9bcc8add82b02d3c6e3018b1847ba358399e6101))
* **core:** fall back to the next provider with UseFallback ([9bcc8ad](https://github.com/MarcelRoozekrans/Minos.NET/commit/9bcc8add82b02d3c6e3018b1847ba358399e6101))
* **core:** fallback span tags, the minos.fallbacks counter and log events 1017 to 1020 ([9bcc8ad](https://github.com/MarcelRoozekrans/Minos.NET/commit/9bcc8add82b02d3c6e3018b1847ba358399e6101))
* **di:** resolve an escalation target by its client key ([acc5f39](https://github.com/MarcelRoozekrans/Minos.NET/commit/acc5f397fe91dbd9a75c356d61a61c673c15fe71))
* **di:** resolve fallback steps by their client keys ([9bcc8ad](https://github.com/MarcelRoozekrans/Minos.NET/commit/9bcc8add82b02d3c6e3018b1847ba358399e6101))
* **recording:** record call statuses and fallback routes in record version 4 ([9bcc8ad](https://github.com/MarcelRoozekrans/Minos.NET/commit/9bcc8add82b02d3c6e3018b1847ba358399e6101))
* **recording:** record the escalation path per answer in record version 3 ([acc5f39](https://github.com/MarcelRoozekrans/Minos.NET/commit/acc5f397fe91dbd9a75c356d61a61c673c15fe71))


### Performance Improvements

* **recording:** build recorded answers in one array, saving 184 B per recorded decision ([acc5f39](https://github.com/MarcelRoozekrans/Minos.NET/commit/acc5f397fe91dbd9a75c356d61a61c673c15fe71))


### Documentation

* document escalation on the pipeline, observability, recording and AOT pages ([acc5f39](https://github.com/MarcelRoozekrans/Minos.NET/commit/acc5f397fe91dbd9a75c356d61a61c673c15fe71))
* document UseFallback on the pipeline, observability and recording pages ([9bcc8ad](https://github.com/MarcelRoozekrans/Minos.NET/commit/9bcc8add82b02d3c6e3018b1847ba358399e6101))

## [1.9.0](https://github.com/MarcelRoozekrans/Minos.NET/compare/v1.8.1...v1.9.0) (2026-11-04)


### Features

* **recording:** add UseShadowRecording for a candidate from the Build services ([#313](https://github.com/MarcelRoozekrans/Minos.NET/issues/313)) ([381217c](https://github.com/MarcelRoozekrans/Minos.NET/commit/381217c880e06bcf10800c35f59bda90409c6d80))


### Documentation

* add the Running decisions locally and privately guide ([4b157d9](https://github.com/MarcelRoozekrans/Minos.NET/commit/4b157d920a7e2313e098da020f2195b3a234d4a6))


### Tests

* **tests:** test the running-locally guide's example app and its report figures ([4b157d9](https://github.com/MarcelRoozekrans/Minos.NET/commit/4b157d920a7e2313e098da020f2195b3a234d4a6))

## [1.8.1](https://github.com/MarcelRoozekrans/Minos.NET/compare/v1.8.0...v1.8.1) (2026-11-01)


### Documentation

* Banking77 shadow report, TypeSafe against the local model, Phase 9.4 part 2 ([#309](https://github.com/MarcelRoozekrans/Minos.NET/issues/309)) ([fd8b754](https://github.com/MarcelRoozekrans/Minos.NET/commit/fd8b75469eb550cb98b3a0d078a7b5e8b9d424a4))
* describe the shadow report folder and how its run is started ([d893feb](https://github.com/MarcelRoozekrans/Minos.NET/commit/d893febf8c2877730c215c1656075343ac0ab2d9))

## [1.8.0](https://github.com/MarcelRoozekrans/Minos.NET/compare/v1.7.1...v1.8.0) (2026-10-31)


### Features

* add minos shadow-report ([75abc31](https://github.com/MarcelRoozekrans/Minos.NET/commit/75abc31c0822cab5c7654ab8ae026626d5b6b9a9))
* build a shadow report of agreement and calibration from recorded decisions ([75abc31](https://github.com/MarcelRoozekrans/Minos.NET/commit/75abc31c0822cab5c7654ab8ae026626d5b6b9a9))
* **recording:** record the candidate's answers in a shadow part of the decision record ([75abc31](https://github.com/MarcelRoozekrans/Minos.NET/commit/75abc31c0822cab5c7654ab8ae026626d5b6b9a9))
* **recording:** run a candidate provider beside the primary in the background with shadow mode ([75abc31](https://github.com/MarcelRoozekrans/Minos.NET/commit/75abc31c0822cab5c7654ab8ae026626d5b6b9a9))


### Documentation

* **recording:** document shadow mode, the shadow write and the shadow report ([75abc31](https://github.com/MarcelRoozekrans/Minos.NET/commit/75abc31c0822cab5c7654ab8ae026626d5b6b9a9))

## [1.7.1](https://github.com/MarcelRoozekrans/Minos.NET/compare/v1.7.0...v1.7.1) (2026-10-31)


### Dependencies

* update zeroalloc shipped dependencies ([#302](https://github.com/MarcelRoozekrans/Minos.NET/issues/302)) ([b30ef9d](https://github.com/MarcelRoozekrans/Minos.NET/commit/b30ef9dc1eac160186611a44fbc8d17c255a51ab))

## [1.7.0](https://github.com/MarcelRoozekrans/Minos.NET/compare/v1.6.0...v1.7.0) (2026-10-30)


### Features

* add minos export for recorded decisions ([16b54aa](https://github.com/MarcelRoozekrans/Minos.NET/commit/16b54aa8cea9cfb01afed47d20e607050a78056b))
* export recorded decisions with confirmed outcomes as a labelled dataset ([16b54aa](https://github.com/MarcelRoozekrans/Minos.NET/commit/16b54aa8cea9cfb01afed47d20e607050a78056b))
* write the signal outcomes of exported decisions to a companion file ([16b54aa](https://github.com/MarcelRoozekrans/Minos.NET/commit/16b54aa8cea9cfb01afed47d20e607050a78056b))


### Documentation

* document exporting recorded decisions to a dataset ([16b54aa](https://github.com/MarcelRoozekrans/Minos.NET/commit/16b54aa8cea9cfb01afed47d20e607050a78056b))


### Dependencies

* update dependency zeroalloc.validation to 2.3.5 ([#293](https://github.com/MarcelRoozekrans/Minos.NET/issues/293)) ([3150421](https://github.com/MarcelRoozekrans/Minos.NET/commit/3150421a82e42144a38c1ee11ed029f8fa22321d))
* update zeroalloc shipped dependencies ([#298](https://github.com/MarcelRoozekrans/Minos.NET/issues/298)) ([aae1366](https://github.com/MarcelRoozekrans/Minos.NET/commit/aae1366b6491ab894031a79033b30e06c40f1f67))
* update zeroalloc shipped dependencies to 3.6.1 ([#290](https://github.com/MarcelRoozekrans/Minos.NET/issues/290)) ([cd61ea1](https://github.com/MarcelRoozekrans/Minos.NET/commit/cd61ea1e3ed76cbdd457bbe9aadb7867b2cd27f7))

## [1.6.0](https://github.com/MarcelRoozekrans/Minos.NET/compare/v1.5.0...v1.6.0) (2026-10-28)


### Features

* evaluation results keep each answer's probability source ([#288](https://github.com/MarcelRoozekrans/Minos.NET/issues/288)) ([286ccc7](https://github.com/MarcelRoozekrans/Minos.NET/commit/286ccc7c1732f60e1cbfc419eb556930a6a75629))
* let a decision client scope its cache entries with CacheScope ([#287](https://github.com/MarcelRoozekrans/Minos.NET/issues/287)) ([10d1295](https://github.com/MarcelRoozekrans/Minos.NET/commit/10d129586109f15b81bd649a73c50a82b5aa2e97))
* limit the chat bridge's parallel calls with MaxParallelCalls ([#284](https://github.com/MarcelRoozekrans/Minos.NET/issues/284)) ([c7f91ab](https://github.com/MarcelRoozekrans/Minos.NET/commit/c7f91abb94f6c13884efeef4f1cc97379cc8ab6e))


### Bug Fixes

* a probability or confidence outside 0 to 1 is an InvalidResponse ([#285](https://github.com/MarcelRoozekrans/Minos.NET/issues/285)) ([33f0293](https://github.com/MarcelRoozekrans/Minos.NET/commit/33f02935a2da98f7633217791363e4615385b40b)), closes [#260](https://github.com/MarcelRoozekrans/Minos.NET/issues/260)


### Dependencies

* update zeroalloc shipped dependencies to 3.6.0 ([#282](https://github.com/MarcelRoozekrans/Minos.NET/issues/282)) ([e65da4b](https://github.com/MarcelRoozekrans/Minos.NET/commit/e65da4b4ba313568f52034e16fb83173b0bca0bb))

## [1.5.0](https://github.com/MarcelRoozekrans/Minos.NET/compare/v1.4.2...v1.5.0) (2026-10-28)


### Features

* add Minos.NET.Extensions.AI, an IDecisionClient over IChatClient ([#276](https://github.com/MarcelRoozekrans/Minos.NET/issues/276)) ([7c802b7](https://github.com/MarcelRoozekrans/Minos.NET/commit/7c802b79b8fc8c69ca047592f6a4d0a692e77748))


### Dependencies

* update zeroalloc shipped dependencies to 3.5.0 ([#277](https://github.com/MarcelRoozekrans/Minos.NET/issues/277)) ([c09bbd9](https://github.com/MarcelRoozekrans/Minos.NET/commit/c09bbd933b779e821e87908456a7d37ac9733cdb))

## [1.4.2](https://github.com/MarcelRoozekrans/Minos.NET/compare/v1.4.1...v1.4.2) (2026-10-26)


### Documentation

* add family and Built on ZeroAlloc sections ([#271](https://github.com/MarcelRoozekrans/Minos.NET/issues/271)) ([8ed7899](https://github.com/MarcelRoozekrans/Minos.NET/commit/8ed78999a1afe93933d6895591df822dd44c5fd3))

## [1.4.1](https://github.com/MarcelRoozekrans/Minos.NET/compare/v1.4.0...v1.4.1) (2026-10-25)


### Dependencies

* update zeroalloc shipped dependencies to 3.4.0 ([#267](https://github.com/MarcelRoozekrans/Minos.NET/issues/267)) ([9d94344](https://github.com/MarcelRoozekrans/Minos.NET/commit/9d94344086aa5be0e46f2e0614da28d1167ae110))

## [1.4.0](https://github.com/MarcelRoozekrans/Minos.NET/compare/v1.3.0...v1.4.0) (2026-10-23)


### Features

* a cancelled dataset run keeps its paid results ([03cf231](https://github.com/MarcelRoozekrans/Minos.NET/commit/03cf231a1614e27de9de6122ff74919a99f6f64e))


### Bug Fixes

* **caching:** a client that reports a relative endpoint can be cached ([#258](https://github.com/MarcelRoozekrans/Minos.NET/issues/258)) ([5f40ebe](https://github.com/MarcelRoozekrans/Minos.NET/commit/5f40ebe362459d0f2f5acb587ca8d47366dc8668)), closes [#254](https://github.com/MarcelRoozekrans/Minos.NET/issues/254)


### Tests

* **docs:** no LINQ inside a loop in two docs tests ([#264](https://github.com/MarcelRoozekrans/Minos.NET/issues/264)) ([176cd2c](https://github.com/MarcelRoozekrans/Minos.NET/commit/176cd2c08b1f047ca64a623f307406acbc2a11b7))

## [1.3.0](https://github.com/MarcelRoozekrans/Minos.NET/compare/v1.2.2...v1.3.0) (2026-10-23)


### Features

* **recording:** Minos.NET.Recording records decisions, outcomes and erasures, Phase 9.1 ([a8c0eb5](https://github.com/MarcelRoozekrans/Minos.NET/commit/a8c0eb5a36b1946df7a5e2ec4a8d433b2bfa7f88))

## [1.2.2](https://github.com/MarcelRoozekrans/Minos.NET/compare/v1.2.1...v1.2.2) (2026-10-22)


### Dependencies

* update zeroalloc shipped dependencies ([#248](https://github.com/MarcelRoozekrans/Minos.NET/issues/248)) ([b5cab65](https://github.com/MarcelRoozekrans/Minos.NET/commit/b5cab657b2c11ce8e8c651b28d0217388cbba0d0))

## [1.2.1](https://github.com/MarcelRoozekrans/Minos.NET/compare/v1.2.0...v1.2.1) (2026-10-18)


### Documentation

* choosing a provider and a threshold, Phase 8.4 ([7bfda34](https://github.com/MarcelRoozekrans/Minos.NET/commit/7bfda3492f3ad447991ba0512cad67684d638f49))


### Tests

* count the request on every path in the state cost tests ([#236](https://github.com/MarcelRoozekrans/Minos.NET/issues/236)) ([a946a5a](https://github.com/MarcelRoozekrans/Minos.NET/commit/a946a5adbe638a350929a51c625c1887a98abc0e))

## [1.2.0](https://github.com/MarcelRoozekrans/Minos.NET/compare/v1.1.1...v1.2.0) (2026-10-17)


### Features

* the minos tool, with Minos.NET.Evaluation on NuGet, Phase 8.3 ([4d9883f](https://github.com/MarcelRoozekrans/Minos.NET/commit/4d9883f35cceda56dad943a8ca9e6879d1e8bdb0))

## [1.1.1](https://github.com/MarcelRoozekrans/Minos.NET/compare/v1.1.0...v1.1.1) (2026-10-16)


### Documentation

* **docs:** record what the live run proved about OpenRouter provider preferences ([#214](https://github.com/MarcelRoozekrans/Minos.NET/issues/214)) ([cba51b3](https://github.com/MarcelRoozekrans/Minos.NET/commit/cba51b3b89b48e799f4f7c67122a62e6c5c60d64))


### Dependencies

* update dependency zeroalloc.results to 1.4.4 ([#220](https://github.com/MarcelRoozekrans/Minos.NET/issues/220)) ([aa0f446](https://github.com/MarcelRoozekrans/Minos.NET/commit/aa0f4463e3d2c9d71087d372056e954892edf5c7))
* update zeroalloc shipped dependencies to 3.3.4 ([#221](https://github.com/MarcelRoozekrans/Minos.NET/issues/221)) ([85dea6a](https://github.com/MarcelRoozekrans/Minos.NET/commit/85dea6a8b76b2aaf9b208b11fa6c81ba67bccd3b))

## [1.1.0](https://github.com/MarcelRoozekrans/Minos.NET/compare/v1.0.1...v1.1.0) (2026-10-15)


### Features

* **systemone:** OpenRouter provider preferences, zero data retention ([b4d3db8](https://github.com/MarcelRoozekrans/Minos.NET/commit/b4d3db84d2118dfc13005b82ef24db626a143bc9))


### Bug Fixes

* **ci:** drop the nuget.org check that cannot fail ([#209](https://github.com/MarcelRoozekrans/Minos.NET/issues/209)) ([ad890e7](https://github.com/MarcelRoozekrans/Minos.NET/commit/ad890e70cfeb6ae9e0963e52dbdaa3a72d5c801c))
* **deps:** update dependency @typesafe-ai/sdk to v0.7.0 ([#208](https://github.com/MarcelRoozekrans/Minos.NET/issues/208)) ([dfaa3f8](https://github.com/MarcelRoozekrans/Minos.NET/commit/dfaa3f82aed8c8295d3e4aa5a939716df0621967))


### Dependencies

These are the lowest versions the 1.1.0 packages require. If your project references one of them at a lower version, raise it, or the restore fails with NU1605:

* **Minos.NET:**
  * ZeroAlloc.Resilience 3.3.4, from 3.3.3;
  * ZeroAlloc.Results 1.4.2, from 1.4.1;
  * ZeroAlloc.Validation 2.3.2, from 2.3.1.
* **Minos.NET.SystemOne:**
  * ZeroAlloc.Rest 3.3.3, from 3.3.2;
  * ZeroAlloc.Rest.SystemTextJson 3.3.3, from 3.3.2;
  * ZeroAlloc.Results 1.4.2, from 1.4.1.

The `@typesafe-ai/sdk` update under Bug Fixes only touches the benchmark harness; no package changed.


### Documentation

* **ci:** explain a 409 from nuget.org, and record the reserved-prefix block ([#197](https://github.com/MarcelRoozekrans/Minos.NET/issues/197)) ([e0154ac](https://github.com/MarcelRoozekrans/Minos.NET/commit/e0154ac18ecb1cdfe8f2ec6e7157b00bc8b1b320))

## [1.0.1](https://github.com/MarcelRoozekrans/Minos.NET/compare/v1.0.0...v1.0.1) (2026-10-13)


### Bug Fixes

* **ci:** fail a release run when a version is already on nuget.org ([#194](https://github.com/MarcelRoozekrans/Minos.NET/issues/194)) ([820297c](https://github.com/MarcelRoozekrans/Minos.NET/commit/820297c83d20b0d81ba72b1836a641780e7a2651))

## [1.0.0](https://github.com/MarcelRoozekrans/Minos.NET/compare/v0.13.1...v1.0.0) (2026-10-13)


### Documentation

* describe the published 1.0 in the README, the guide and the site ([42b0d9e](https://github.com/MarcelRoozekrans/Minos.NET/commit/42b0d9e8acbeaa2c033f9a3451eb164c31fbd7f7))


### Tests

* stop the pack tests hanging on MSBuild nodes that hold their pipes ([42b0d9e](https://github.com/MarcelRoozekrans/Minos.NET/commit/42b0d9e8acbeaa2c033f9a3451eb164c31fbd7f7))


### Continuous Integration

* publish releases to nuget.org through Trusted Publishing ([42b0d9e](https://github.com/MarcelRoozekrans/Minos.NET/commit/42b0d9e8acbeaa2c033f9a3451eb164c31fbd7f7))

## [0.13.1](https://github.com/MarcelRoozekrans/Minos.NET/compare/v0.13.0...v0.13.1) (2026-10-13)


### Documentation

* **benchmarks:** re-verify AOT, trim and benchmarks on the 1.0 API, Phase 7.4 ([#191](https://github.com/MarcelRoozekrans/Minos.NET/issues/191)) ([b668f72](https://github.com/MarcelRoozekrans/Minos.NET/commit/b668f7279632245d362cb9fad103e0db5dfe98ce))


### Tests

* live verification on the 1.0 API, Phase 7.3 ([#189](https://github.com/MarcelRoozekrans/Minos.NET/issues/189)) ([5a12750](https://github.com/MarcelRoozekrans/Minos.NET/commit/5a127503f16a30e0aec93a1787d8de65f2cba207))

## [0.13.0](https://github.com/MarcelRoozekrans/Minos.NET/compare/v0.12.0...v0.13.0) (2026-10-13)


### ⚠ BREAKING CHANGES

* **core:** DecisionClientMetadata.Endpoint now includes the path, so cache keys change and a distributed cache starts cold.
* **core:** [Criteria] is now [Criterion].
* **core:** The built-set EvaluateAsync overloads return QuestionSetAnswers.
* **core:** Named arguments Definition: and State: become definition: and state:.
* **core:** Use TryGetString instead.
* **core:** QuestionAnswer.Value is now Probability for a Noul and Expected for a Score.
* **core:** Choice, Score, KeyedChoice and KeyedScore can no longer be constructed directly; test through a fake IDecisionClient.
* **core:** DecisionResponse.Provider is now UpstreamProvider.
* **core:** DecisionUsage.InputTokens and OutputTokens are int?, and Usage is set when any count or the cost is reported.
* **core:** DecisionCapabilities.Images and ModelListing, and their configuration keys, are now SupportsImages and SupportsModelListing.
* **systemone:** SystemOneClient, SystemOneClientOptions, SystemOneClientServiceBuilder and AddSystemOneClient are now SystemOneDecisionClient, SystemOneDecisionClientOptions, SystemOneDecisionClientServiceBuilder and AddSystemOneDecisionClient.
* **systemone:** SystemOneDefaults.ApiKeyEnvironmentVariable and BaseAddressEnvironmentVariable are now TypeSafeApiKeyEnvironmentVariable and TypeSafeBaseAddressEnvironmentVariable.
* **systemone:** SystemOneResponse.Provider is now UpstreamProvider; the wire name is unchanged.
* **systemone:** Callers built against ListModelsAsync recompile.
* **systemone:** A malformed raw SystemOneRequest throws ArgumentException before sending, and one with no Model sends the client's configured model instead of jev-latest.
* **caching:** Remove using Minos.Caching and using Minos.RateLimiting.
* **caching:** Expiration and LocalCacheExpiration above 365 days throw ArgumentOutOfRangeException.
* **caching:** A call on a disposed caching or rate-limiting stage throws ObjectDisposedException.
* **openai:** Registered OpenAI and System One clients wait on the container's TimeProvider when one is registered.

### Features

* **caching:** DecisionCacheOptions.UseDistributedCache turns the distributed level off ([91cc456](https://github.com/MarcelRoozekrans/Minos.NET/commit/91cc4569dca053d7683dc330ec3bc18e98ecb484))
* **core:** add GetRequiredService to DecisionClientExtensions ([91cc456](https://github.com/MarcelRoozekrans/Minos.NET/commit/91cc4569dca053d7683dc330ec3bc18e98ecb484))
* **core:** let a stage set Id, UpstreamProvider and IsCached on a response ([91cc456](https://github.com/MarcelRoozekrans/Minos.NET/commit/91cc4569dca053d7683dc330ec3bc18e98ecb484))
* **core:** make the DecisionError constructor that takes failures public ([91cc456](https://github.com/MarcelRoozekrans/Minos.NET/commit/91cc4569dca053d7683dc330ec3bc18e98ecb484))
* **core:** the client endpoint is the full address calls go to ([91cc456](https://github.com/MarcelRoozekrans/Minos.NET/commit/91cc4569dca053d7683dc330ec3bc18e98ecb484))


### Bug Fixes

* **caching:** refuse an expiration above 365 days ([91cc456](https://github.com/MarcelRoozekrans/Minos.NET/commit/91cc4569dca053d7683dc330ec3bc18e98ecb484))
* **caching:** throw ObjectDisposedException from a disposed caching or rate-limiting stage ([91cc456](https://github.com/MarcelRoozekrans/Minos.NET/commit/91cc4569dca053d7683dc330ec3bc18e98ecb484))
* **core:** keep partial usage on DecisionResponse ([91cc456](https://github.com/MarcelRoozekrans/Minos.NET/commit/91cc4569dca053d7683dc330ec3bc18e98ecb484))
* **core:** treat a usage that reports nothing as no usage ([91cc456](https://github.com/MarcelRoozekrans/Minos.NET/commit/91cc4569dca053d7683dc330ec3bc18e98ecb484))
* **openai:** wait on the container's TimeProvider in a registered client's own retries ([91cc456](https://github.com/MarcelRoozekrans/Minos.NET/commit/91cc4569dca053d7683dc330ec3bc18e98ecb484))
* **systemone:** accept a raw usage object with one token count missing ([91cc456](https://github.com/MarcelRoozekrans/Minos.NET/commit/91cc4569dca053d7683dc330ec3bc18e98ecb484))
* **systemone:** validate a raw request and send the client's model when it names none ([91cc456](https://github.com/MarcelRoozekrans/Minos.NET/commit/91cc4569dca053d7683dc330ec3bc18e98ecb484))


### Code Refactoring

* **caching:** move the caching and rate-limiting stages into the Minos namespace ([91cc456](https://github.com/MarcelRoozekrans/Minos.NET/commit/91cc4569dca053d7683dc330ec3bc18e98ecb484))
* **core:** DecisionRequest constructor parameters are camelCase ([91cc456](https://github.com/MarcelRoozekrans/Minos.NET/commit/91cc4569dca053d7683dc330ec3bc18e98ecb484))
* **core:** make the map-taking answer constructors internal ([91cc456](https://github.com/MarcelRoozekrans/Minos.NET/commit/91cc4569dca053d7683dc330ec3bc18e98ecb484))
* **core:** name the capability flags SupportsImages and SupportsModelListing ([91cc456](https://github.com/MarcelRoozekrans/Minos.NET/commit/91cc4569dca053d7683dc330ec3bc18e98ecb484))
* **core:** remove DecisionContent.IsString ([91cc456](https://github.com/MarcelRoozekrans/Minos.NET/commit/91cc4569dca053d7683dc330ec3bc18e98ecb484))
* **core:** rename Answers to QuestionSetAnswers ([91cc456](https://github.com/MarcelRoozekrans/Minos.NET/commit/91cc4569dca053d7683dc330ec3bc18e98ecb484))
* **core:** rename DecisionResponse.Provider to UpstreamProvider ([91cc456](https://github.com/MarcelRoozekrans/Minos.NET/commit/91cc4569dca053d7683dc330ec3bc18e98ecb484))
* **core:** rename the Criteria attribute to Criterion ([91cc456](https://github.com/MarcelRoozekrans/Minos.NET/commit/91cc4569dca053d7683dc330ec3bc18e98ecb484))
* **core:** split QuestionAnswer.Value into Probability and Expected ([91cc456](https://github.com/MarcelRoozekrans/Minos.NET/commit/91cc4569dca053d7683dc330ec3bc18e98ecb484))
* **systemone:** name the System One client family SystemOneDecisionClient ([91cc456](https://github.com/MarcelRoozekrans/Minos.NET/commit/91cc4569dca053d7683dc330ec3bc18e98ecb484))
* **systemone:** prefix the TypeSafe environment variable constants with TypeSafe ([91cc456](https://github.com/MarcelRoozekrans/Minos.NET/commit/91cc4569dca053d7683dc330ec3bc18e98ecb484))
* **systemone:** rename SystemOneResponse.Provider to UpstreamProvider ([91cc456](https://github.com/MarcelRoozekrans/Minos.NET/commit/91cc4569dca053d7683dc330ec3bc18e98ecb484))
* **systemone:** replace the optional token on ListModelsAsync with an overload pair ([91cc456](https://github.com/MarcelRoozekrans/Minos.NET/commit/91cc4569dca053d7683dc330ec3bc18e98ecb484))


### Documentation

* **openai:** label the OpenAI client as not yet tested against the live API ([91cc456](https://github.com/MarcelRoozekrans/Minos.NET/commit/91cc4569dca053d7683dc330ec3bc18e98ecb484))
* upgrading to 1.0, the renames and behaviour changes ([91cc456](https://github.com/MarcelRoozekrans/Minos.NET/commit/91cc4569dca053d7683dc330ec3bc18e98ecb484))

## [0.12.0](https://github.com/MarcelRoozekrans/Minos.NET/compare/v0.11.4...v0.12.0) (2026-10-12)


### Features

* **caching:** UseCaching stage in a new Minos.NET.Caching package, over IMemoryCache and an optional IDistributedCache ([cf10eaa](https://github.com/MarcelRoozekrans/Minos.NET/commit/cf10eaa104e067b4628f00b4e6f114077d150d69))
* **core:** DecisionResponse.IsCached, the minos.cache.hit tag and the Cached field on log event 1001 ([cf10eaa](https://github.com/MarcelRoozekrans/Minos.NET/commit/cf10eaa104e067b4628f00b4e6f114077d150d69))
* **ratelimiting:** UseRateLimiting stage in a new Minos.NET.RateLimiting package ([cf10eaa](https://github.com/MarcelRoozekrans/Minos.NET/commit/cf10eaa104e067b4628f00b4e6f114077d150d69))


### Documentation

* the caching and rate-limiting stages and their recommended order ([cf10eaa](https://github.com/MarcelRoozekrans/Minos.NET/commit/cf10eaa104e067b4628f00b4e6f114077d150d69))

## [0.11.4](https://github.com/MarcelRoozekrans/Minos.NET/compare/v0.11.3...v0.11.4) (2026-10-12)


### Documentation

* **milestone:** milestone 7 design, the 1.0 release ([98adacd](https://github.com/MarcelRoozekrans/Minos.NET/commit/98adacd150569868fc1825e9cebc5acdec80b382))

## [0.11.3](https://github.com/MarcelRoozekrans/Minos.NET/compare/v0.11.2...v0.11.3) (2026-10-12)


### Documentation

* **milestone:** milestone 6 audit, FAIL with one fixable gap ([ec75f56](https://github.com/MarcelRoozekrans/Minos.NET/commit/ec75f56898d1cd6a73c12a8fd0f9f505a7eef13e))
* **milestone:** milestone 6 re-audit, PASS ([f332ab0](https://github.com/MarcelRoozekrans/Minos.NET/commit/f332ab04b0a7a96a71f77ce90a0122fac97718c0))
* **roadmap:** add gap phase 6.8 and move the OpenAI-key items to milestone 7 ([ec75f56](https://github.com/MarcelRoozekrans/Minos.NET/commit/ec75f56898d1cd6a73c12a8fd0f9f505a7eef13e))
* **roadmap:** complete phase 6.8 ([f332ab0](https://github.com/MarcelRoozekrans/Minos.NET/commit/f332ab04b0a7a96a71f77ce90a0122fac97718c0))


### Tests

* **tests:** serialize one question set through both protocols, Phase 6.8 ([ec75f56](https://github.com/MarcelRoozekrans/Minos.NET/commit/ec75f56898d1cd6a73c12a8fd0f9f505a7eef13e))

## [0.11.2](https://github.com/MarcelRoozekrans/Minos.NET/compare/v0.11.1...v0.11.2) (2026-10-12)


### Documentation

* **docs:** move the provider sections to a Providers page ([bfea1c8](https://github.com/MarcelRoozekrans/Minos.NET/commit/bfea1c89004a773d9946dd330d9baaaab1966b29))
* **docs:** one capability matrix at the top of the Providers page ([bfea1c8](https://github.com/MarcelRoozekrans/Minos.NET/commit/bfea1c89004a773d9946dd330d9baaaab1966b29))
* **docs:** switching providers, a local server and adding OpenAI ([bfea1c8](https://github.com/MarcelRoozekrans/Minos.NET/commit/bfea1c89004a773d9946dd330d9baaaab1966b29))
* **docs:** the provider-switch sample's answers side by side ([05b2098](https://github.com/MarcelRoozekrans/Minos.NET/commit/05b2098c7efabd1b0e1dd2ce858ab435b0c203b9))
* **samples:** recordings per provider and an active provider in the sample host ([bfea1c8](https://github.com/MarcelRoozekrans/Minos.NET/commit/bfea1c89004a773d9946dd330d9baaaab1966b29))
* **samples:** the provider-switch sample ([bfea1c8](https://github.com/MarcelRoozekrans/Minos.NET/commit/bfea1c89004a773d9946dd330d9baaaab1966b29))


### Tests

* **samples:** replay the provider-switch sample's recorded TypeSafe, OpenRouter and local answers ([05b2098](https://github.com/MarcelRoozekrans/Minos.NET/commit/05b2098c7efabd1b0e1dd2ce858ab435b0c203b9))

## [0.11.1](https://github.com/MarcelRoozekrans/Minos.NET/compare/v0.11.0...v0.11.1) (2026-10-12)


### Bug Fixes

* **conformance:** keep no account identifier or derived field in a recording ([826ff7f](https://github.com/MarcelRoozekrans/Minos.NET/commit/826ff7f256cb864994329f7c14e64ff9ce900ce5))


### Documentation

* **docs:** the conformance fixtures are recorded ([826ff7f](https://github.com/MarcelRoozekrans/Minos.NET/commit/826ff7f256cb864994329f7c14e64ff9ce900ce5))


### Tests

* **conformance:** replay the TypeSafe and OpenRouter fixtures recorded on main ([826ff7f](https://github.com/MarcelRoozekrans/Minos.NET/commit/826ff7f256cb864994329f7c14e64ff9ce900ce5))

## [0.11.0](https://github.com/MarcelRoozekrans/Minos.NET/compare/v0.10.0...v0.11.0) (2026-10-12)


### Features

* **conformance:** fifteen shape, distribution, multi-question, error and model checks ([0107b17](https://github.com/MarcelRoozekrans/Minos.NET/commit/0107b1776ca0bf32fff7611bd1b9cab2745938eb))
* **conformance:** Minos.NET.Conformance with targets, probes, fixtures and the report ([0107b17](https://github.com/MarcelRoozekrans/Minos.NET/commit/0107b1776ca0bf32fff7611bd1b9cab2745938eb))
* **conformance:** the runner, with live, record and replay modes ([0107b17](https://github.com/MarcelRoozekrans/Minos.NET/commit/0107b1776ca0bf32fff7611bd1b9cab2745938eb))
* **core:** log and trace the request id of a failed call ([0107b17](https://github.com/MarcelRoozekrans/Minos.NET/commit/0107b1776ca0bf32fff7611bd1b9cab2745938eb))
* **core:** read DecisionError.RequestId from the provider's request-id header ([0107b17](https://github.com/MarcelRoozekrans/Minos.NET/commit/0107b1776ca0bf32fff7611bd1b9cab2745938eb))


### Documentation

* **docs:** the Conformance page and request ids ([0107b17](https://github.com/MarcelRoozekrans/Minos.NET/commit/0107b1776ca0bf32fff7611bd1b9cab2745938eb))


### Tests

* **conformance:** replay the TypeSafe, OpenRouter and OpenAI fixtures ([0107b17](https://github.com/MarcelRoozekrans/Minos.NET/commit/0107b1776ca0bf32fff7611bd1b9cab2745938eb))

## [0.10.0](https://github.com/MarcelRoozekrans/Minos.NET/compare/v0.9.0...v0.10.0) (2026-10-11)


### ⚠ BREAKING CHANGES

* **core:** SystemOneCapabilities and SystemOneQuestionKinds from 0.9.0 become Minos.DecisionCapabilities and Minos.QuestionKinds in the core. SystemOneClientOptions.Capabilities takes a DecisionCapabilities, and a client answers GetService for DecisionCapabilities.

### Features

* **core:** DecisionCapabilities, QuestionKinds and the Refused error kind, shared by every provider ([c728625](https://github.com/MarcelRoozekrans/Minos.NET/commit/c72862581c7ca502b85e7910ae17788f2fccbffe))
* **core:** image state with DecisionImage and DecisionRequest.Images ([c728625](https://github.com/MarcelRoozekrans/Minos.NET/commit/c72862581c7ca502b85e7910ae17788f2fccbffe))
* **openai:** Minos.NET.OpenAI for OpenAI's /v1/decisions, in beta ([c728625](https://github.com/MarcelRoozekrans/Minos.NET/commit/c72862581c7ca502b85e7910ae17788f2fccbffe))
* **systemone:** send images as content parts in the state ([c728625](https://github.com/MarcelRoozekrans/Minos.NET/commit/c72862581c7ca502b85e7910ae17788f2fccbffe))


### Documentation

* **docs:** provider differences, images and the OpenAI adapter ([c728625](https://github.com/MarcelRoozekrans/Minos.NET/commit/c72862581c7ca502b85e7910ae17788f2fccbffe))


### Tests

* **tests:** image, Clef and Luna live tests through OpenRouter ([c728625](https://github.com/MarcelRoozekrans/Minos.NET/commit/c72862581c7ca502b85e7910ae17788f2fccbffe))

## [0.9.0](https://github.com/MarcelRoozekrans/Minos.NET/compare/v0.8.0...v0.9.0) (2026-10-11)


### ⚠ BREAKING CHANGES

* **systemone:** DecisionClient, DecisionClientOptions, DecisionProvider, DecisionDefaults and the raw System One types move to the Minos.NET.SystemOne package and namespace Minos.SystemOne, renamed SystemOneClient, SystemOneClientOptions, SystemOneProvider and SystemOneDefaults. The core Minos.NET package no longer depends on ZeroAlloc.Rest.
* **di:** AddDecisionClient now takes a client factory. The options-based registrations are AddSystemOneClient in Minos.NET.SystemOne and return SystemOneClientServiceBuilder, which carries HttpClient; DecisionClientServiceBuilder no longer does. Minos.NET.DependencyInjection no longer brings Microsoft.Extensions.Http or Microsoft.Extensions.Options.ConfigurationExtensions; Minos.NET.SystemOne does.
* **systemone:** SystemOneClientOptions.Model is nullable and defaults to the preset's model; providers without a default model must set it. The raw-call and model-list logs name the provider by its telemetry name, such as typesafe.
* **systemone:** a Choice question with more than 255 options now returns Unsupported with MIN203 on the TypeSafe and OpenRouter presets instead of being sent; Capabilities.MaxChoiceOptions raises the limit. ListModelsAsync on a provider without model listing returns Model listing is not available on the provider.

### Features

* **systemone:** capability flags checked before a request is sent ([87dd073](https://github.com/MarcelRoozekrans/Minos.NET/commit/87dd073984f356bb11a0ede66ad6304fa0746338))
* **systemone:** presets for vLLM Semantic Router and custom servers, with optional auth ([87dd073](https://github.com/MarcelRoozekrans/Minos.NET/commit/87dd073984f356bb11a0ede66ad6304fa0746338))


### Code Refactoring

* **di:** provider-neutral DI with AddSystemOneClient in Minos.NET.SystemOne ([87dd073](https://github.com/MarcelRoozekrans/Minos.NET/commit/87dd073984f356bb11a0ede66ad6304fa0746338))
* **systemone:** move the /v1/systemone protocol into Minos.NET.SystemOne ([87dd073](https://github.com/MarcelRoozekrans/Minos.NET/commit/87dd073984f356bb11a0ede66ad6304fa0746338))


### Documentation

* **docs:** presets, capabilities and AddSystemOneClient ([87dd073](https://github.com/MarcelRoozekrans/Minos.NET/commit/87dd073984f356bb11a0ede66ad6304fa0746338))


### Tests

* **tests:** recorded fixtures for every preset and a local systemone server job ([87dd073](https://github.com/MarcelRoozekrans/Minos.NET/commit/87dd073984f356bb11a0ede66ad6304fa0746338))

## [0.8.0](https://github.com/MarcelRoozekrans/Minos.NET/compare/v0.7.0...v0.8.0) (2026-10-10)


### ⚠ BREAKING CHANGES

* **core:** IDecisionClient no longer declares the raw EvaluateAsync or ListModelsAsync, and its typed default methods are now extension methods in DecisionClientExtensions. A fake implements EvaluateAsync of a DecisionRequest, GetService and Dispose.
* **core:** the typed and built-set members of DecisionClient are now extension methods, and UseStandardPipeline set to false leaves the bare transport. minos.operation and the log Operation are evaluate-set for every neutral call, event 1001 logs the provider as its metadata name, and typed spans gain gen_ai.response.id and minos.usage.cost.
* **di:** every AddDecisionClient overload returns DecisionClientServiceBuilder, and the HttpClient builder is reached through its HttpClient property.

### Features

* **core:** DecisionClient runs the standard pipeline over the neutral transport ([cc4b223](https://github.com/MarcelRoozekrans/Minos.NET/commit/cc4b223afaff2c1fa86a0650072dc92375da03ce))
* **core:** DelegatingDecisionClient, DecisionClientBuilder and AsBuilder for composing pipeline stages ([cc4b223](https://github.com/MarcelRoozekrans/Minos.NET/commit/cc4b223afaff2c1fa86a0650072dc92375da03ce))
* **core:** IDecisionClient is one neutral EvaluateAsync over DecisionRequest ([cc4b223](https://github.com/MarcelRoozekrans/Minos.NET/commit/cc4b223afaff2c1fa86a0650072dc92375da03ce))
* **core:** LoggingDecisionClient stage and UseLogging ([cc4b223](https://github.com/MarcelRoozekrans/Minos.NET/commit/cc4b223afaff2c1fa86a0650072dc92375da03ce))
* **core:** OpenTelemetryDecisionClient stage and UseOpenTelemetry ([cc4b223](https://github.com/MarcelRoozekrans/Minos.NET/commit/cc4b223afaff2c1fa86a0650072dc92375da03ce))
* **core:** RetryingDecisionClient stage, UseRetries and DecisionRetryOptions ([cc4b223](https://github.com/MarcelRoozekrans/Minos.NET/commit/cc4b223afaff2c1fa86a0650072dc92375da03ce))
* **di:** AddDecisionClient returns the pipeline builder of the registration ([cc4b223](https://github.com/MarcelRoozekrans/Minos.NET/commit/cc4b223afaff2c1fa86a0650072dc92375da03ce))


### Bug Fixes

* **deps:** ZeroAlloc.Rest 3.3.1 so the endpoint path costs nothing ([cc4b223](https://github.com/MarcelRoozekrans/Minos.NET/commit/cc4b223afaff2c1fa86a0650072dc92375da03ce))

## [0.7.0](https://github.com/MarcelRoozekrans/Minos.NET/compare/v0.6.0...v0.7.0) (2026-10-10)


### ⚠ BREAKING CHANGES

* **core:** replace the systemone literal and parser with the neutral definition
* **core:** IQuestionSet drops QuestionsUtf8 and Parse for a static Definition and a static Create over AnswerSlots, QuestionSet drops QuestionsUtf8 for Definition, AnswerReader is removed, DecisionOptionSet drops IndexOfKey, MIN102 reserves the property names Definition and Create instead of Parse and QuestionsUtf8, and an empty Key on a question or a Criteria attribute is now the build error MIN106 instead of an empty wire key.

### Features

* **core:** add a provider-neutral question set definition that generated and built sets expose ([b919ba3](https://github.com/MarcelRoozekrans/Minos.NET/commit/b919ba3c061df451ee24aec511e4c953bf0fc7f7))
* **core:** let a criterion be read back from a definition ([b919ba3](https://github.com/MarcelRoozekrans/Minos.NET/commit/b919ba3c061df451ee24aec511e4c953bf0fc7f7))


### Bug Fixes

* **deps:** move pydantic_core with pydantic so the benchmark requirements install ([23af2d6](https://github.com/MarcelRoozekrans/Minos.NET/commit/23af2d6cbb2f4f97ac21cb89ff1ae61176717e25))


### Code Refactoring

* **core:** replace the systemone literal and parser with the neutral definition ([b919ba3](https://github.com/MarcelRoozekrans/Minos.NET/commit/b919ba3c061df451ee24aec511e4c953bf0fc7f7))

## [0.6.0](https://github.com/MarcelRoozekrans/Minos.NET/compare/v0.5.3...v0.6.0) (2026-10-10)


### ⚠ BREAKING CHANGES

* **core:** the package ids are now Minos.NET and Minos.NET.DependencyInjection, the namespace is Minos, and the public types follow the Minos naming rule: Questions, QuestionSet, Answer, Criterion, IDecisionClient, DecisionClient, DecisionError, AddDecisionClient. Analyzer rule ids JEV0xx become MIN0xx, the runtime builder failure is MIN108, and the analyzer category is Minos. The telemetry source and meter are Minos with minos.* attribute keys, the logger category is Minos.DecisionClient with log messages prefixed Minos, and the HttpClient name and User-Agent are Minos.NET. The DecisionContent exception texts, the generated hint names *.Questions.g.cs and the __minos_ field prefix, and the project and docs URLs change with it.

### Code Refactoring

* **core:** rename ZeroAlloc.Jev to Minos ([d74c0d6](https://github.com/MarcelRoozekrans/Minos.NET/commit/d74c0d61a1443ae28e6b7d68f23f0a07e2562ba4))

## [0.5.3](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/compare/v0.5.2...v0.5.3) (2026-10-09)


### Tests

* **tests:** pin that OpenRouter rejects jev-preview, and document it ([6f97863](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/6f97863477b7f05f4108536b53d701c49eb34cf4))

## [0.5.2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/compare/v0.5.1...v0.5.2) (2026-10-09)


### Documentation

* **docs:** add the phase 5.4 design and implementation plan from a first live run against TypeSafe ([38b92b8](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/38b92b850151a38526a3d15bea055761c3c082ac))
* **docs:** record that TypeSafe documents no Retry-After and that versioned model ids are accepted ([38b92b8](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/38b92b850151a38526a3d15bea055761c3c082ac))
* **docs:** show the 422 body TypeSafe really sends and how to read its problems ([38b92b8](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/38b92b850151a38526a3d15bea055761c3c082ac))


### Tests

* **tests:** assert the live 422 shape instead of throwing when it changes ([38b92b8](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/38b92b850151a38526a3d15bea055761c3c082ac))
* **tests:** check the jev-latest and jev-preview aliases live on both providers ([38b92b8](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/38b92b850151a38526a3d15bea055761c3c082ac))
* **tests:** pin the 422 and 401 bodies TypeSafe really sends ([38b92b8](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/38b92b850151a38526a3d15bea055761c3c082ac))

## [0.5.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/compare/v0.5.0...v0.5.1) (2026-10-07)


### Bug Fixes

* **benchmarks:** restore a pydantic_core that pydantic accepts, and stop Renovate updating it on its own ([5e72229](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/5e72229d5edb854e7f7b3aba4e743b3c4401dff7))
* **samples:** measure the allocation gates without the pool refill their forced collection caused ([5e72229](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/5e72229d5edb854e7f7b3aba4e743b3c4401dff7))


### Documentation

* **docs:** describe the whole-assembly AOT check and the entry-point coverage rule ([5e72229](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/5e72229d5edb854e7f7b3aba4e743b3c4401dff7))
* **docs:** trace the allocation creep since Phase 3 to the measuring loop, not the library ([5e72229](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/5e72229d5edb854e7f7b3aba4e743b3c4401dff7))
* **roadmap:** split live and alias verification into Phase 5.4 and move the 1.0 release to Phase 5.5 ([5e72229](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/5e72229d5edb854e7f7b3aba4e743b3c4401dff7))


### Tests

* **samples:** require the AOT smoke app to exercise every public entry point, default interface methods included ([5e72229](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/5e72229d5edb854e7f7b3aba4e743b3c4401dff7))
* **tests:** measure the zero-allocation unit tests through AllocationGate ([5e72229](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/5e72229d5edb854e7f7b3aba4e743b3c4401dff7))

## [0.5.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/compare/v0.4.0...v0.5.0) (2026-10-04)


### Features

* **benchmarks:** add reusable comparison runners, a physical-core split and a merge script that turns every harness's results into Markdown tables ([c3382a5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/c3382a582c1558dccf33f0cfdd1902c90edbe6e5))
* **benchmarks:** compare ZeroAlloc.Jev with a hand-written HttpClient client, JevSharp, TypeSafe.AI.Sdk, Jev.Net and TypeSafe's official JS and Python SDKs against one local Kestrel mock ([c3382a5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/c3382a582c1558dccf33f0cfdd1902c90edbe6e5))


### Bug Fixes

* **core:** read the package version from the release manifest, mark builds that are not releases as -local, and fail the build when the manifest has no semantic version ([c3382a5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/c3382a582c1558dccf33f0cfdd1902c90edbe6e5))


### Documentation

* **docs:** publish the client comparison from three CI runs in the performance guide ([c3382a5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/c3382a582c1558dccf33f0cfdd1902c90edbe6e5))


### Dependencies

* **deps:** adopt ZeroAlloc.Rest 3.2.1, which drops about 384 B of per-call transport allocations, and tighten every Native AOT allocation budget to match ([c3382a5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/c3382a582c1558dccf33f0cfdd1902c90edbe6e5))

## [0.4.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/compare/v0.3.3...v0.4.0) (2026-10-04)


### ⚠ BREAKING CHANGES

* **generator:** drop the analyzer rules JEV108 and JEV109; the run-time builder still reports JEV108
* **core:** construct JevError with a kind and a message, and set StatusCode, RetryAfter, Detail and Exception as init properties
* **core:** number JevErrorKind from 1 so default is no kind, and add JevErrorKind.Disposed
* **core:** remove the builder's keyed Choice, keyed Score and enum Score overloads that have no configurator
* **core:** rename NoulAttribute.True and False to WhenTrue and WhenFalse
* **core:** rename the client's ct parameters to cancellationToken
* **core:** remove Json = true from the question-set attributes; build structured JSON sets at run time with JevContent and JevCriterion.Json

### Features

* **core:** construct JevError with a kind and a message, and set StatusCode, RetryAfter, Detail and Exception as init properties ([f622ff5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/f622ff57565ac7c91f60327336acd67f4f705b52))
* **core:** give Noul value equality and hide JevOptionSet from IntelliSense ([f622ff5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/f622ff57565ac7c91f60327336acd67f4f705b52))
* **core:** number JevErrorKind from 1 so default is no kind, and add JevErrorKind.Disposed ([f622ff5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/f622ff57565ac7c91f60327336acd67f4f705b52))
* **core:** remove Json = true from the question-set attributes; build structured JSON sets at run time with JevContent and JevCriterion.Json ([f622ff5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/f622ff57565ac7c91f60327336acd67f4f705b52))
* **core:** remove the builder's keyed Choice, keyed Score and enum Score overloads that have no configurator ([f622ff5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/f622ff57565ac7c91f60327336acd67f4f705b52))
* **core:** rename NoulAttribute.True and False to WhenTrue and WhenFalse ([f622ff5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/f622ff57565ac7c91f60327336acd67f4f705b52))
* **core:** rename the client's ct parameters to cancellationToken ([f622ff5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/f622ff57565ac7c91f60327336acd67f4f705b52))
* **core:** set error.type to the exception's full type name on a thrown call's span, without its message, with ZeroAlloc.Telemetry 1.11.0 ([f622ff5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/f622ff57565ac7c91f60327336acd67f4f705b52))
* **generator:** drop the analyzer rules JEV108 and JEV109; the run-time builder still reports JEV108 ([f622ff5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/f622ff57565ac7c91f60327336acd67f4f705b52))


### Bug Fixes

* **core:** return Disposed for a call in flight when its client is disposed, and never retry once disposed ([f622ff5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/f622ff57565ac7c91f60327336acd67f4f705b52))


### Documentation

* **docs:** document disposal, the error kinds and JevError construction, and the public API review for 1.0 ([f622ff5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/f622ff57565ac7c91f60327336acd67f4f705b52))

## [0.3.3](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/compare/v0.3.2...v0.3.3) (2026-10-03)


### Documentation

* **docs:** put the guide on jev.zeroalloc.net (Phase 4.4) ([#88](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/issues/88)) ([a4676d6](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/a4676d6b572518fa015e6d9cd047edaeaec46a0c))

## [0.3.2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/compare/v0.3.1...v0.3.2) (2026-10-02)


### Documentation

* **docs:** add the user guide: getting started, question types, typed evaluation, run-time question sets, client and errors, dependency injection, observability, Native AOT, diagnostics, testing your code, patterns, samples and performance ([5326126](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/5326126ec5ac25de3ad0c682c96c31d5242a1cbb))


### Tests

* **docs:** check the guide's front matter, internal links and anchors, next steps, and the tables and figures it copies from the code ([5326126](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/5326126ec5ac25de3ad0c682c96c31d5242a1cbb))

## [0.3.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/compare/v0.3.0...v0.3.1) (2026-10-02)


### Documentation

* **samples:** add guardrails, intent-routing and re-ranking cookbook samples that run live, record from OpenRouter, or replay checked-in answers offline ([a163615](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/a163615be4f76aeab75490ed795fa9f3a460c608))


### Tests

* **samples:** replay every cookbook sample in CI, pin its recorded decisions, snapshot its report and scan the recordings for keys ([a163615](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/a163615be4f76aeab75490ed795fa9f3a460c608))

## [0.3.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/compare/v0.2.0...v0.3.0) (2026-10-02)


### Features

* **core:** add ConfidenceThresholds and ConfidenceTier, which place an answer's confidence in a Low, Medium or High tier without allocating ([55a85db](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/55a85db040b636501be297ed84ee6c8b1cb17309))
* **core:** add Normalized to Score and KeyedScore, putting the expected level on a 0 to 1 scale ([55a85db](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/55a85db040b636501be297ed84ee6c8b1cb17309))


### Documentation

* **docs:** add guides for speculative fan-out, confidence routing, composite scoring and intent routing, with C# snippets that compile and run in CI ([55a85db](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/55a85db040b636501be297ed84ee6c8b1cb17309))


### Tests

* **samples:** gate ConfidenceThresholds.Classify and Normalized at 0 B under Native AOT ([55a85db](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/55a85db040b636501be297ed84ee6c8b1cb17309))

## [0.2.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/compare/v0.1.0...v0.2.0) (2026-10-01)


### Features

* **core:** add JevClient constructors that take an ILoggerFactory; a null factory logs nothing, and a constructor call with two null literals no longer compiles because it is ambiguous ([b1709a2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/b1709a2fe2819231b2c70aa9f6f8d30d36fd609a))
* **core:** add JevClientOptions.Validate ([12ef375](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/12ef375a1ea9a26f4c53f85295d11ffee8ff117a))
* **core:** add JevCriterion for structured option and level descriptions ([78874a2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/78874a23103562b4bd38dbd8a6931c2ec26ee066))
* **core:** add the instrumented operations interface ([b118b5c](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/b118b5c83158d9aa3c6d83a44811b9d2d8e29c3a))
* **core:** add the telemetry names and the deferred response reads ([b118b5c](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/b118b5c83158d9aa3c6d83a44811b9d2d8e29c3a))
* **core:** build question sets at run time with JevQuestionSet.CreateBuilder ([78874a2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/78874a23103562b4bd38dbd8a6931c2ec26ee066))
* **core:** check built question sets against the analyzers' rules and fail with the new JevErrorKind.InvalidQuestions ([78874a2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/78874a23103562b4bd38dbd8a6931c2ec26ee066))
* **core:** configure a factory-created httpclient as the client configures its own ([d1c0f53](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/d1c0f53eed2dd6b7d23bcfda3e0703f77a592fed))
* **core:** evaluate built question sets through IJevClient and JevClient ([78874a2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/78874a23103562b4bd38dbd8a6931c2ec26ee066))
* **core:** log each evaluation, model listing, retried attempt and unexpected exception through ILogger, with source-generated LoggerMessage events 1001 to 1006 that never carry the state, questions, answers, API key, header values or error body ([b1709a2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/b1709a2fe2819231b2c70aa9f6f8d30d36fd609a))
* **core:** read a built set's answers through typed handles with JevAnswers ([78874a2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/78874a23103562b4bd38dbd8a6931c2ec26ee066))
* **core:** trace and measure every client operation ([b118b5c](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/b118b5c83158d9aa3c6d83a44811b9d2d8e29c3a))
* **di:** bind AddJevClient options from IConfiguration ([12ef375](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/12ef375a1ea9a26f4c53f85295d11ffee8ff117a))
* **di:** register keyed clients with their own options and httpclient ([d1c0f53](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/d1c0f53eed2dd6b7d23bcfda3e0703f77a592fed))
* **di:** register the default client over ihttpclientfactory ([d1c0f53](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/d1c0f53eed2dd6b7d23bcfda3e0703f77a592fed))
* **di:** validate AddJevClient options at startup ([12ef375](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/12ef375a1ea9a26f4c53f85295d11ffee8ff117a))


### Bug Fixes

* **core:** reject a timeout httpclient cannot hold before configuring anything ([d1c0f53](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/d1c0f53eed2dd6b7d23bcfda3e0703f77a592fed))
* **core:** require the legend on score answers, as the TypeSafe API does, so every evaluation path rejects a Score answer without it ([3a43c88](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/3a43c88567c805343a3862bda6caedbc0651bdce))


### Documentation

* **docs:** document configuration binding and startup validation ([12ef375](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/12ef375a1ea9a26f4c53f85295d11ffee8ff117a))
* **docs:** document dependency injection ([d1c0f53](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/d1c0f53eed2dd6b7d23bcfda3e0703f77a592fed))
* **docs:** document the client's telemetry ([b118b5c](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/b118b5c83158d9aa3c6d83a44811b9d2d8e29c3a))
* document question sets built at run time ([78874a2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/78874a23103562b4bd38dbd8a6931c2ec26ee066))
* document the client's log events, levels, privacy and cost ([b1709a2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/b1709a2fe2819231b2c70aa9f6f8d30d36fd609a))


### Dependencies

* add Microsoft.Extensions.Logging.Abstractions 10.0.0 as a runtime dependency ([b1709a2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/b1709a2fe2819231b2c70aa9f6f8d30d36fd609a))
* add ZeroAlloc.Validation 2.0.3 as a runtime dependency ([78874a2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/78874a23103562b4bd38dbd8a6931c2ec26ee066))

## 0.1.0 (2026-09-28)


### Features

* **core:** add JevAnswerReader for typed noul, choice and score answers ([70be00d](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/70be00d5f4dcc3eb3caf8df8162b97bd1dffa868))
* **core:** add JevClient for typesafe and openrouter over zeroalloc.rest ([981f2e0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/981f2e0c8c6ac313678684d6fea77a00d2bacd92))
* **core:** add JevClientOptions and resolve settings from the environment ([163d64f](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/163d64fcc6bfbb384df6d61673a2724c5b087e8d))
* **core:** add jevcontent factories for typed values and utf-8 json ([19948f6](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/19948f61bd9b1561316745aa5b9641ebd4cedbec))
* **core:** add JevContent for text or structured JSON values ([3272a0e](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/3272a0e31a60c7cee6b289a750f0d8f6c0760b1d))
* **core:** add JevError and map zeroalloc.rest failures to it ([da3dfa5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/da3dfa5e8591133972d88061fe0c9f736c0bbe21))
* **core:** add openrouter response fields and provider defaults ([9104e80](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/9104e805ed4e2518452fa215e7ca32437a80e449))
* **core:** add question generator project with snake_case and json text helpers ([ebc3067](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/ebc30674a50012391023c615128c748b57cd834a))
* **core:** add request wire model and json context ([c67ee13](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/c67ee13f6b77982a94124a19c5467441a76e6ebe))
* **core:** add response and models wire model ([21c7d39](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/21c7d39da603c9b9512868234b634f85a9665b84))
* **core:** add retry options with the official sdk's defaults ([a18eeb7](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/a18eeb7577eca067f8999a10a3513a6801299a1b))
* **core:** add typed answer types, option sets and question attributes ([1103f29](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/1103f295bee972a792bff718cebe7a5da6c32c37))
* **core:** add typed EvaluateAsync overloads to IJevClient ([a19e50b](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/a19e50bf5a7e4b3e10b3d2f790945bd9ae6095ca))
* **core:** evaluate typed question sets over a raw zero-allocation path ([2b9b9a8](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/2b9b9a8c88779778fcc8dd9df7cb61dec1288858))
* **core:** generate question json and typed answer parsers for jevquestions types ([97148ba](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/97148bae0fbe74ddd12bfd95db425cc4a3773202))
* **core:** retry transient failures with backoff and retry-after ([6f3a2ce](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/6f3a2ceb5c219c677d8b870a3638834f60e9995a))
* **core:** retry transient failures with backoff and retry-after (phase 1.6) ([7d3dce6](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/7d3dce6b1d46c5a1a4fe75de36e57b78609e7500))
* **core:** scaffold Jev.Net library and test project ([0b888af](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/0b888af43614d3c0cef177cc3d46d85c831df6a2))
* **core:** send X-TypeSafe-Retry-Count on retries ([df84932](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/df84932a7f319ddca1305f229f914f30eb6dd628))
* **generator:** add a strict json minifier for attribute text ([6be6780](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/6be67803e1cdc471a3812ddb49f2d3e3d8c6e2d1))
* **generator:** add code fixes that describe choice options and score levels ([a886c8f](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/a886c8f1ea820c365c3c1ac937980486d5c60514))
* **generator:** check json text and example entries for empty text and state names ([59c3774](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/59c3774d96beefe158b52ea90f6fef5eaac89d5a))
* **generator:** enforce the jev api rules at compile time ([be56b65](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/be56b656934cc518a0b15ce0a90633e110f31b23))
* **generator:** link question sets to a typed state with State ([deeb63d](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/deeb63d37900406d3ecae680be663de6591a285f))
* **generator:** send examples and not-for as a criterion object ([226e2ed](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/226e2ed95eedc013589c719d8f81c67ad8d9d460))
* **generator:** send json instructions and descriptions checked at compile time ([5c66c95](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/5c66c954d62e38b3b6646bf3f362f5184d89c75c))
* **generator:** stub the question properties of an invalid set ([c3c77ac](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/c3c77ac6c790433b97978f5e4d3a8574d9d9f67b))


### Bug Fixes

* **core:** accept padded typed states and size raw reads sensibly ([06e0c15](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/06e0c159ecc0e01e299a304e8b066966fa5b9ef3))
* **core:** compare probability maps by value and stop boxing on the error path ([b99ca77](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/b99ca77b7faf3162d24d5ea1366fdaa10ad3536c))
* **core:** compile generated code for empty enums, keyword names and separator keys ([8124da9](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/8124da982d89001b24041d6e1b2b2c9693ce88ac))
* **core:** document retry behaviour on options and error kinds ([4ad2503](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/4ad250346ce21fcd0c8ca02ee0ec96b9b860461e))
* **core:** drop the per-thread answers buffer and document mocking of typed overloads ([184165e](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/184165e1d03b9d36c793e2e52da6344cce750f3d))
* **core:** name the option parameter and stop boxing in Choice/Score equality ([e3343e4](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/e3343e43098bc422222a290c1b2d9604ebd33f1d))
* **core:** pack the generator from its real build output ([452f08b](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/452f08bfac9f8a7e3ef02915b7a17f531960ec7c))
* **core:** parse every retry-after form and the retry-after-ms header ([def22d6](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/def22d66bb63c847077cbb93ca27169ee44003c2))
* **core:** reject base addresses with a query or fragment ([8a4c151](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/8a4c1518944cbbd18f8976d1dea6f7df8b9e4beb))
* **core:** reject non-finite retry-after-ms and fix delta-seconds and RFC 850 year edge cases ([6358e11](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/6358e110e7230bedf7a61be0e425371d5692b568))
* **core:** reject nulls and non-content json in the wire model ([c6df3ec](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/c6df3ecadd4c91f95a30271954cc07cdafac07bb))
* **core:** share the declined-exception unwrap and make the retry tests deterministic ([fe27e52](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/fe27e52ba4e8f5d61287e4ea3a19ffff1b812ee2))
* **core:** skip a leading UTF-8 BOM and check arguments before disposal ([fef35fb](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/fef35fb1a5af0943be705efd013a6e81e6946258))
* **core:** use constructor overloads without optional parameters and track hlq001 upstream ([2a9f4db](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/2a9f4db9c528731b74c252b7b3e71a5f543ec244))
* **core:** validate borrowed and configured base addresses, scope TYPESAFE_BASE_URL, and harden keys ([7d2504d](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/7d2504df0e02a6c00ae6a7956a8ab6fd26791d86))
* **generator:** accept array state types in [JevQuestions(State = ...)] ([a6a7d89](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/a6a7d89fb623e1cdb9f54fe58882fd598bf0a8cc))
* **generator:** cap json text nesting at 60 levels to fit the request ([3420b19](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/3420b1943f2901b8465ebca9f2a8473d3a547b80))
* **generator:** catch colliding, modified, file-local and required-member question sets ([1a79b67](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/1a79b675975d990a724e3420a624ce7263469e10))
* **generator:** escape non-ASCII characters in CSharpLiteral ([d0c6cae](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/d0c6cae3a04bf53615c720f8fcc69b49b7923679))
* **generator:** find required members inherited from a base type ([8924a7f](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/8924a7fb2a05eea311a4abf0ecec3486301d0e3d))
* **generator:** give jev003 advice that fits the empty text ([9d4d538](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/9d4d5384b7f5d0d5f665228b8982314eb815456c))
* **generator:** keep the description code fix compiling and in the file's style ([8ab6781](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/8ab6781dfbb90c7feab428ba89be286b8b9a8c19))
* **generator:** name every jev101 shape rule in its message ([05229ac](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/05229ac7171410345b77d1f6852459fd479f7ed4))
* **generator:** reject static State types and round out State test coverage ([876f122](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/876f122c4720f3c56e0facd4e19fc03393164dfb))
* **generator:** report enum rules from the enum so the ide shows them ([2fda78d](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/2fda78d4c1716d6c9c3cd49d12ff6ca867eefa43))
* **generator:** send a lone surrogate as the replacement character ([a6943b4](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/a6943b4fce260bf941d2cd4f4c68376b07bd81d0))
* **generator:** state the reproduced importadder defects and split the jev003 message test ([861b359](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/861b3590a39baf28765aa927b891b77f66d873de))
* **generator:** stub every partial question property of an invalid set ([8cca886](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/8cca886ff8508194d32779106db201d00cb77f74))
* **generator:** stub jev101 sets a partial part can complete and report in generated code ([f1191d1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/f1191d1bef184868adf8a1c9125d62bc8482d2cb))


### Code Refactoring

* **core:** keep the single-value json check inside jevcontent ([476a358](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/476a358325d1e9ef0ab93924a1d4f8b2a82795e1))
* **core:** make wire model types classes and close the hierarchies ([7aed6d8](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/7aed6d8428e2da4aa16d5589ae08d6fd5a6b72fb))
* **core:** rename jev.net to zeroalloc.jev ([79b0f13](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/79b0f138fe2661beb443e1e9c977e7f330a0fb28))
* **core:** rethrow declined exceptions through RethrowDeclined ([cc7e904](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/cc7e9040b5c61c2242ef75dac0ae7cd5809a228d))
* **generator:** keep rule descriptors out of the generator ([156e6a8](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/156e6a83f7760a52447872ef687408de9b2e02f8))
* **generator:** report question-set diagnostics from an analyzer ([8aaf43e](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/8aaf43e516b95c5b63d8a3ab8b7cb224305818cb))


### Documentation

* add upstream zeroalloc gap analysis with filed issues ([60a0e3f](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/60a0e3f8e97efb1978abf5ad658acb6773dc7098))
* bring planning docs up to date for phase 1.5 ([e0837a9](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/e0837a9ff6616e61e4ce1915e5c3dba1543ba1d6))
* correct the readme diagnostics section ([2875c5d](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/2875c5d93c11606a72028c263ddd4b54c3396913))
* describe zeroalloc.jev in the readme and planning docs ([cf41625](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/cf416259712af920aeb062215d458fd8a557f8d8))
* document structured criteria, json text and the content factories ([5aed924](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/5aed9245f3fa5c04f83df48e1ac3e9ee1061ae2c))
* document the minimum toolchain and trigger the org website on docs changes ([c6195f3](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/c6195f3a974bc89aff98d73e427b4a6199fe09e8))
* document typed evaluation in the README ([96d0d4a](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/96d0d4a9b6d6e2bc0391a753c3610837150858d4))
* explain the JEV_LIVE=1 opt-in for live tests ([2ac15d7](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/2ac15d72a84bcff786285c767137514a50c544a7))
* fix the typed-evaluation README snippets and wording ([0f6adf1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/0f6adf1249443bc541847d3577b7f99f47eba216))
* **generator:** link the importadder workarounds to their tracking issue ([434b23c](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/434b23c581465ef883378fc599a960b9dca0ba1b))
* link phase 1.3 and 1.4 follow-ups to their issues ([e5cd956](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/e5cd956d5c771e6531585aa20e40783b07c091db))
* place per-request data in state and qualify the content numbers ([dbebf0b](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/dbebf0b2a79d1d30f931d9cc10a7655fde81ad0c))
* **roadmap:** add jevquestions source generator roadmap change ([528ab13](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/528ab13779a29104fd8d15d10c388e36412c962e))
* **roadmap:** add openrouter as a first-class provider for phases 1.3 and 1.6 ([39df0f6](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/39df0f650110dc3108df426659b8fedeb7dcf6fa))
* **roadmap:** add org ruleset and pull request workflow to phase 1.5 design ([64f04e8](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/64f04e888e15c994301d978afaf0e432c971d415))
* **roadmap:** add phase 1.1 implementation plan ([6efd06b](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/6efd06b5963ed5938bcf4097e2c91c87d84a11bb))
* **roadmap:** add phase 1.1 repo scaffolding design ([a7ab63b](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/a7ab63b4382ac8c1e71231bd0991fabde0d884aa))
* **roadmap:** add phase 1.2 implementation plan ([7ee8035](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/7ee8035b9b70e6d20902d738ff89d37b5bd73a6e))
* **roadmap:** add phase 1.2 wire model design ([df8d8d1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/df8d8d1992a773a1522ca47964945d96b224cfcd))
* **roadmap:** add phase 1.3 question generator core design ([14decd3](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/14decd3b853f8a9432d85aa2c441878153813247))
* **roadmap:** add phase 1.3 question generator core plan ([13d8a91](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/13d8a916d37c90ce3d0baf23ad3dd4d48424f4be))
* **roadmap:** add phase 1.4 transport and error model design ([55d12ab](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/55d12ab9610dcfe53aed96876c16cf40cf10addd))
* **roadmap:** add phase 1.4 transport and error model plan ([d267f6c](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/d267f6c3849a01fecbe8874bf88b4f4a63b85daa))
* **roadmap:** add phase 1.5 rename impact analysis ([42e10e3](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/42e10e3e6745ad3f120141861d0e1bf1b63577b0))
* **roadmap:** add phase 1.5 rename to zeroalloc.jev design ([60e7ea0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/60e7ea0117f5ee0954001493f51483ecee3b02b6))
* **roadmap:** add phase 1.5 rename to zeroalloc.jev plan ([e9c65db](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/e9c65db802b45c302690bd5df2829b1a8e3dd8a9))
* **roadmap:** add phase 1.6 resilience design ([ff424e2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/ff424e24ecf23811f1e65ca6b17be0d73706f673))
* **roadmap:** add phase 1.6 resilience plan ([354209d](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/354209d685d62e7d59b00882e86c25723ebf71d9))
* **roadmap:** add phase 1.7 test harness design ([e48f584](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/e48f584ea82ab7556f1b6d73779c1be9e2805f73))
* **roadmap:** add phase 1.7 test harness plan ([34e3eb8](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/34e3eb895ee06eb53d470746cf91004d9a03f042))
* **roadmap:** add phase 1.8 ci and release pipeline design ([5b1a589](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/5b1a589adce9a6dc4e09d87e6488fd4e1f489c82))
* **roadmap:** add phase 1.8 ci and release pipeline plan ([cf896a5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/cf896a5f12ac63f98e68f9b93f27187925048a28))
* **roadmap:** add phase 2.1 typed evaluation design ([cc33f2f](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/cc33f2ffb52e0a41f1e4bfaf7361b73deb1b7db7))
* **roadmap:** add phase 2.1 typed evaluation plan ([3ea38af](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/3ea38af7f5c1c3856ec7f16895b460c3ddf89d5c))
* **roadmap:** add phase 2.2 analyzers and code fixes design ([f1ec27e](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/f1ec27efefb4fad7f92870b44c554b587cf52f1d))
* **roadmap:** add phase 2.2 analyzers and code fixes plan ([824dc8e](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/824dc8e48c5366a64498f66cb1013b1dcbcc9e7c))
* **roadmap:** add roadmap design spec ([6c44e98](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/6c44e98d61232dca68a1dc7de5e06ef5c314f0dc))
* **roadmap:** check off phase 1.1 plan tasks ([4bb44ee](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/4bb44ee2e920dda3fcdde498a7e3d1fa2922749a))
* **roadmap:** check off phase 1.2 plan and record follow-ups ([3d76652](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/3d76652e5e47849df29b15c2c09ea6c47ad3520c))
* **roadmap:** check off phase 1.3 plan and record follow-ups ([19a0442](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/19a0442dad9835643f81b6b354587c5ec7fd9874))
* **roadmap:** check off phase 1.4 plan and record follow-ups ([4cb335b](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/4cb335b84642c22c0728ab0ca46f086da1ae5d3c))
* **roadmap:** check off the phase 2.3 plan ([338eea2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/338eea2d8d4973c618730d0427dc7bded51ca51e))
* **roadmap:** design phase 2.3 structured instructions and criteria ([a3af406](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/a3af406a9695d8bd5bf3b8bfe15e2c616fd9a250))
* **roadmap:** link upstream ZeroAlloc.Rest accessibility issue ([d048ec1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/d048ec1e61b70e6419c819e4835ba83801da86b7))
* **roadmap:** move JEV107 with the rest into Phase 2.2 ([990df8b](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/990df8bd1f7f0fa8419c2010096eeb8482823fc2))
* **roadmap:** name jev001-006 and both description code fixes for phase 2.2 ([a917057](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/a917057b20abada688287eeb19d9867f26880db7))
* **roadmap:** plan phase 2.3 structured instructions and criteria ([ae56465](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/ae5646542b727fbcbb7a6be33189cc576a041da7))
* **roadmap:** record phase 1.1 follow-ups for later phases ([3b5e5d4](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/3b5e5d446236b4e976b1c14367266cf7b3b1f786))
* **roadmap:** require an explicit opt-in for the live smoke tests ([bc78cb0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/bc78cb0785669601398c047387534cbfa7d7e751))
* **roadmap:** stop promising alpha NuGet publishing this phase dropped ([13b2460](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/13b2460063facff3206157db0d3b5ee9804adfa0))
* **roadmap:** sync phase 1.2 spec with review rulings ([361629c](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/361629c05d70605b3b1c9fe71ea35bb936bd84dd))
* **roadmap:** update phase 1.5 design for the public repository ([dfc9c9f](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/dfc9c9f52d7b733b493fe454eb4675aa3b0cc77b))
* split the SDK requirement for using vs. building the package ([2960590](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/2960590a89b85f69f7a8d73e894651559a838879))
* **state:** record the retry-count follow-up and point to milestone 2 ([3f8431f](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/3f8431fbcca4afc673f7e6daf3113876c8d47c6c))


### Tests

* **benchmarks:** add a Noul-only typed benchmark alongside the triage one ([be6f492](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/be6f4929b31e59160ead7c8fe0e9e1bc18c36571))
* **benchmarks:** add a typed EvaluateAsync benchmark next to the untyped one ([8d3a012](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/8d3a012a366901e6c8708841284162fcafacae0a))
* **benchmarks:** add parse and client benchmarks with the org smoke gate ([ced7fdc](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/ced7fdcaeecb2f215c1cf55cfb0d2cc405229094))
* **benchmarks:** measure the default resilience path, not a bypassed one ([db76b28](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/db76b28f8866ec4c1f480a493846726e745b8319))
* **core:** cover key casing, partial criteria and type info resolution ([4eca29e](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/4eca29e87bfa30a10d0e7ec98cf1f880321e75e8))
* **generator:** run every lone surrogate case through appendjsonstring ([60c4d6d](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/60c4d6dacefb42327867132d8d3702aa14c5c46f))
* **samples:** add a native aot smoke app for the client and generator ([429f871](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/429f8714b1b213f04131c2f3987520283c3842e8))
* **samples:** check retries in the native aot smoke app ([1ff71a0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/1ff71a08e4d44b850fa3b664c436fe1c1b6788bb))
* **samples:** correct allocation-gate and comment wording in the AOT smoke app ([c9b8961](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/c9b89619fd9cf91272b0230b3674e3a9ab4d4ad0))
* **samples:** exercise typed evaluation and its DIM fallback under Native AOT ([5728151](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/572815118d2e84cd84176e86fc3208118ec02172))
* **samples:** gate allocations and every warning in the native aot smoke app ([0d8f439](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/0d8f439a92ddbb9f559dc001c5f6ee67bc426d08))
* **samples:** gate structured questions and the content factories under native aot ([1c1035f](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/1c1035f7172e0fd722ea4059de2e7a394f382fa5))
* **samples:** widen the EvaluateRoundTrip allocation budget for linux-x64 ([212715f](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/212715fd60d468a5f9e6522301b16b81dbe7cb32))
* **tests:** add live smoke tests that skip without api keys ([e646de0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/e646de070ca58045b1cdb672d43d689e0d316935))
* **tests:** add wiremock integration tests for the wire format and providers ([f3c817f](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/f3c817fe91a82da8c24d5781462488356220c012))
* **tests:** assert the non-ascii literal parses without diagnostics ([191506f](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/191506f2145197963fd3fd3c60b18cc81c9ceafe))
* **tests:** build the integration request from public types ([cb486f0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/cb486f07fe9cd5ef018563acbb2b2f6f44810ee2))
* **tests:** cover base address and api key hardening, dispose borrowed http clients ([911349f](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/911349ff86e4aef14b42389d6ad5bfcc523767de))
* **tests:** cover empty 200 bodies as invalid responses ([98772a6](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/98772a6ea287f34980aa3281cb23b4214f81707c))
* **tests:** cover empty enums, escape edge cases and diagnostic locations ([52c9ec2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/52c9ec22d7111250e36e7bcc8054019cc4bca9c8))
* **tests:** cover errors, retries, time-outs and network failures over real http ([470b6f9](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/470b6f9a09f5dff8d7800a4a59d56cdc4b49599a))
* **tests:** cover generator caching for question sets with diagnostics ([4e44fca](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/4e44fca21c7304db91398efea0a00f544a788c72))
* **tests:** cover question generator diagnostics jev101-jev106 ([6a2d8d6](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/6a2d8d6ede293db6315f0280ccaa1c02b3cd6683))
* **tests:** cover the edge cases tracked in [#17](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/issues/17) ([b795ac5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/b795ac59a290e405c66bf63036fe089c4770a47b))
* **tests:** expect the platform new line when a document has none to follow ([9911f49](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/9911f49d316070bdc7fa98600058bdc3bd3b7c4e))
* **tests:** expect the retry-count header absent, not empty, on the first attempt ([ca37a4c](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/ca37a4c63af607a469a6162644b538f89c625f92))
* **tests:** gate typed evaluation over WireMock and the live TypeSafe API ([b844b4b](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/b844b4b62a91040614865f255a5bcf23cf6ae331))
* **tests:** hold a bound socket for the refused-connection test ([f2f8171](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/f2f8171542384893d47dffc40f7f6a27604a67c4))
* **tests:** honour JEV_LIVE_MODEL overrides in the typed live client ([627a2ed](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/627a2ede0d35e3cae162ac7c19d254e4ae48145e))
* **tests:** isolate the WireMock log and reuse the unit test fixture ([e8b7204](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/e8b72047936029bf31f4d0913ef2c254e0e902f9))
* **tests:** log live errors before asserting and cover generated probabilities ([9400e3f](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/9400e3f5426fd73ef686da016ef449b7dc5c24fb))
* **tests:** make the wiremock integration tests deterministic under load ([9e7e886](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/9e7e886f8e99bdc5ff8c1dfe7826b74ea25b1831))
* **tests:** pack the library and inspect the nupkg ([c4729b7](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/c4729b73de8eeb587e36f72460744cee058b76c5))
* **tests:** require JEV_LIVE=1 to run the live smoke tests ([d1ed75c](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/d1ed75c2ea65c2dbccf40858e325082a6f6ed3be))
* **tests:** restore escaped option key in JevAnswerReader test ([05a6a01](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/05a6a01d1417056fb484fed3b81919f48a6bcffc))
* **tests:** send json instructions through the client over real sockets ([318082d](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/318082d2e9c90ee96c0976f5d12bbd4327d570b2))
* **tests:** send structured criteria through the client over real sockets ([633d118](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/633d118eeb8d8aa8145dc31005f875d926575204))
* **tests:** verify generated question sets against the wire fixtures ([e7aacaa](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/commit/e7aacaa55cfcd33c2b3f5147730f1c63e1807aba))

## Changelog
