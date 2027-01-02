## [4.60.23](https://github.com/Ombi-app/Ombi/compare/v4.60.22...v4.60.23) (2027-01-02)



## [4.53.10](https://github.com/Ombi-app/Ombi/compare/v4.53.8...v4.53.10) (2026-05-30)



## [4.60.22](https://github.com/Ombi-app/Ombi/compare/v4.60.21...v4.60.22) (2027-01-02)



## [4.60.21](https://github.com/Ombi-app/Ombi/compare/v4.60.20...v4.60.21) (2027-01-02)


### Bug Fixes

* update Cypress GitHub action for Cypress 15 ([#5501](https://github.com/Ombi-app/Ombi/issues/5501)) ([52ba1ad](https://github.com/Ombi-app/Ombi/commit/52ba1ad2c61c9d75dc5c9ab09cf3fa2a2489d78b))



## [4.60.20](https://github.com/Ombi-app/Ombi/compare/v4.60.19...v4.60.20) (2026-11-06)


### Bug Fixes

* **users:** exclude UserAccessToken and MediaServerToken from JSON output ([#5488](https://github.com/Ombi-app/Ombi/issues/5488)) ([b416e47](https://github.com/Ombi-app/Ombi/commit/b416e47f4b9a8c936ea6aecc32928cbf9e0dd4d5))



## [4.60.19](https://github.com/Ombi-app/Ombi/compare/v4.60.18...v4.60.19) (2026-11-06)



## [4.60.18](https://github.com/Ombi-app/Ombi/compare/v4.60.17...v4.60.18) (2026-11-05)


### Bug Fixes

* **i18n:** keep paginator labels from rendering as translation keys ([#5470](https://github.com/Ombi-app/Ombi/issues/5470)) ([986114f](https://github.com/Ombi-app/Ombi/commit/986114f7ccee818c4170ec712c132a02d103bf18))



## [4.60.17](https://github.com/Ombi-app/Ombi/compare/v4.60.16...v4.60.17) (2026-09-29)


### Bug Fixes

* **jellyfin:** authenticate with the Authorization header (Jellyfin 12.0 disables the legacy Emby authorization methods by default) ([#5475](https://github.com/Ombi-app/Ombi/issues/5475)) ([52aceb7](https://github.com/Ombi-app/Ombi/commit/52aceb74446a29bb5d5d99ca543e78699b03b945))



## [4.60.16](https://github.com/Ombi-app/Ombi/compare/v4.60.15...v4.60.16) (2026-09-04)


### Bug Fixes

* stop the TV discover endpoints duplicating episode data ([#5472](https://github.com/Ombi-app/Ombi/issues/5472)) ([#5473](https://github.com/Ombi-app/Ombi/issues/5473)) ([44e5749](https://github.com/Ombi-app/Ombi/commit/44e5749b2026bf73a6dffb605feadbfd94eac75f))



## [4.60.15](https://github.com/Ombi-app/Ombi/compare/v4.60.14...v4.60.15) (2026-08-06)



## [4.60.14](https://github.com/Ombi-app/Ombi/compare/v4.60.13...v4.60.14) (2026-08-06)



## [4.60.13](https://github.com/Ombi-app/Ombi/compare/v4.60.12...v4.60.13) (2026-08-06)



## [4.60.12](https://github.com/Ombi-app/Ombi/compare/v4.60.11...v4.60.12) (2026-07-29)


### Bug Fixes

* auto-import and link Plex Admin during Plex OAuth login ([#5446](https://github.com/Ombi-app/Ombi/issues/5446)) ([8e1d264](https://github.com/Ombi-app/Ombi/commit/8e1d2647d013e03df6cfea52e704ae535a7fb1b5))



## [4.60.11](https://github.com/Ombi-app/Ombi/compare/v4.60.10...v4.60.11) (2026-07-29)


### Bug Fixes

* resolve user data leakage in BCC mass email templates ([#5444](https://github.com/Ombi-app/Ombi/issues/5444)) [skip ci] ([a5cfb02](https://github.com/Ombi-app/Ombi/commit/a5cfb02d4ab973dd2183b39c3436a3d393818e2f))
* respect Sonarr availability priority for TV episodes ([#5445](https://github.com/Ombi-app/Ombi/issues/5445)) [skip ci] ([ddba9e3](https://github.com/Ombi-app/Ombi/commit/ddba9e3224201fd8a3e195e03e2e3df641973989))
* **settings:** resolve mobile dropdown positioning and horizontal layout overflow ([#5443](https://github.com/Ombi-app/Ombi/issues/5443)) ([1ba4825](https://github.com/Ombi-app/Ombi/commit/1ba48252b6e1b2adbb22ae1d44e81b637cf2877e))



## [4.60.10](https://github.com/Ombi-app/Ombi/compare/v4.60.9...v4.60.10) (2026-07-07)


### Bug Fixes

* resolve discover card details and action visibility on mobile touch devices ([#5442](https://github.com/Ombi-app/Ombi/issues/5442)) ([550af0c](https://github.com/Ombi-app/Ombi/commit/550af0c3d208d6e4d6d04c34831f72b0c02f67cb))



## [4.60.9](https://github.com/Ombi-app/Ombi/compare/v4.60.8...v4.60.9) (2026-07-06)


### Bug Fixes

* **watchlist:** debounce Plex watchlist history pruning to stop re-requests ([#5427](https://github.com/Ombi-app/Ombi/issues/5427)) ([#5440](https://github.com/Ombi-app/Ombi/issues/5440)) ([05bf8f8](https://github.com/Ombi-app/Ombi/commit/05bf8f8693e811377cdbea0f1c84da6eb40da912))



## [4.60.8](https://github.com/Ombi-app/Ombi/compare/v4.60.7...v4.60.8) (2026-07-02)


### Bug Fixes

* **emby:** remove stale records, harden played sync, keep provider-id-less series ([#5439](https://github.com/Ombi-app/Ombi/issues/5439)) ([fd44619](https://github.com/Ombi-app/Ombi/commit/fd44619d84dc4b88235590672673bc9b48531e38))



## [4.60.7](https://github.com/Ombi-app/Ombi/compare/v4.60.6...v4.60.7) (2026-07-01)


### Bug Fixes

* **emby:** make episode sync pagination deterministic and harden multi-episode fill ([#5438](https://github.com/Ombi-app/Ombi/issues/5438)) ([20aecdd](https://github.com/Ombi-app/Ombi/commit/20aecdd1b7d9a00c65706ce240f9691774f5da6f))



## [4.60.6](https://github.com/Ombi-app/Ombi/compare/v4.60.5...v4.60.6) (2026-06-18)


### Bug Fixes

* **dvr:** reset auto-increment in a database-provider-aware way ([#5436](https://github.com/Ombi-app/Ombi/issues/5436)) ([968aeb3](https://github.com/Ombi-app/Ombi/commit/968aeb3ed851a07929c3859258a01a434d6bbd56)), closes [#5435](https://github.com/Ombi-app/Ombi/issues/5435) [#5435](https://github.com/Ombi-app/Ombi/issues/5435)



## [4.60.5](https://github.com/Ombi-app/Ombi/compare/v4.60.4...v4.60.5) (2026-06-15)



## [4.60.4](https://github.com/Ombi-app/Ombi/compare/v4.60.3...v4.60.4) (2026-06-15)


### Bug Fixes

* **tv:** don't mark unaired shows as available ([#5434](https://github.com/Ombi-app/Ombi/issues/5434)) ([782896a](https://github.com/Ombi-app/Ombi/commit/782896af65b511b612da28b5142e3051c84d53fe)), closes [#5433](https://github.com/Ombi-app/Ombi/issues/5433)



## [4.60.3](https://github.com/Ombi-app/Ombi/compare/v4.60.2...v4.60.3) (2026-06-14)



## [4.60.2](https://github.com/Ombi-app/Ombi/compare/v4.60.1...v4.60.2) (2026-06-11)


### Bug Fixes

* **watchlist:** only prune Plex watchlist history on a complete sync ([#5429](https://github.com/Ombi-app/Ombi/issues/5429)) ([186978c](https://github.com/Ombi-app/Ombi/commit/186978c2bfff8b2f481639ca49a3cbd19a23ce38))



## [4.60.1](https://github.com/Ombi-app/Ombi/compare/v4.60.0...v4.60.1) (2026-06-11)


### Bug Fixes

* **requests:** match loading placeholder to compact table view ([#5428](https://github.com/Ombi-app/Ombi/issues/5428)) ([4cc0302](https://github.com/Ombi-app/Ombi/commit/4cc03025190e03ec53db5af5f0f5a9c8ad42a767))



# [4.60.0](https://github.com/Ombi-app/Ombi/compare/v4.53.9...v4.60.0) (2026-06-11)


### Features

* **requests:** add compact view, sorting and user filtering to requests list ([#5424](https://github.com/Ombi-app/Ombi/issues/5424)) ([4e82fb1](https://github.com/Ombi-app/Ombi/commit/4e82fb16e37f15bc684d2da5fa3e43866a7222a6)), closes [#5422](https://github.com/Ombi-app/Ombi/issues/5422)



## [4.53.9](https://github.com/Ombi-app/Ombi/compare/v4.53.10...v4.53.9) (2026-06-09)


### Bug Fixes

* **tv:** materialize TV request search before filtering to avoid EF Core 500 ([#5421](https://github.com/Ombi-app/Ombi/issues/5421)) ([2f5cdd1](https://github.com/Ombi-app/Ombi/commit/2f5cdd160e02f399ba8a63db20e4ac2988291bd5)), closes [#5420](https://github.com/Ombi-app/Ombi/issues/5420)



## [4.53.8](https://github.com/Ombi-app/Ombi/compare/v4.53.7...v4.53.8) (2026-05-30)



## [4.53.7](https://github.com/Ombi-app/Ombi/compare/v4.53.6...v4.53.7) (2026-05-30)



## [4.53.6](https://github.com/Ombi-app/Ombi/compare/v4.59.5...v4.53.6) (2026-05-20)



## [4.59.5](https://github.com/Ombi-app/Ombi/compare/v4.59.4...v4.59.5) (2026-05-20)


### Bug Fixes

* **http:** enable automatic decompression on OmbiClient ([#5410](https://github.com/Ombi-app/Ombi/issues/5410)) ([a002528](https://github.com/Ombi-app/Ombi/commit/a0025284926ebe41ca9ed730216969396f4978bc))



## [4.59.4](https://github.com/Ombi-app/Ombi/compare/v4.59.3...v4.59.4) (2026-05-14)



## [4.59.3](https://github.com/Ombi-app/Ombi/compare/v4.59.2...v4.59.3) (2026-05-02)



## [4.59.2](https://github.com/Ombi-app/Ombi/compare/v4.59.1...v4.59.2) (2026-04-26)



## [4.59.1](https://github.com/Ombi-app/Ombi/compare/v4.53.5...v4.59.1) (2026-04-21)


### Bug Fixes

* **plex:** migrate legacy numeric provider ids during watchlist import ([#5400](https://github.com/Ombi-app/Ombi/issues/5400)) ([fa6d304](https://github.com/Ombi-app/Ombi/commit/fa6d304a0329d7e3493aee9078046a6a87737241))
* **plex:** skip watchlist target when username collision is detected ([#5403](https://github.com/Ombi-app/Ombi/issues/5403)) ([90b386a](https://github.com/Ombi-app/Ombi/commit/90b386a38360b16b97da59fc1f50bf613d866b93))



# [4.59.0](https://github.com/Ombi-app/Ombi/compare/v4.58.5...v4.59.0) (2026-04-20)


### Features

* add auto-update settings UI and improve updater configuration ([#1460](https://github.com/Ombi-app/Ombi/issues/1460)) ([#5394](https://github.com/Ombi-app/Ombi/issues/5394)) ([ba9f972](https://github.com/Ombi-app/Ombi/commit/ba9f9727e527e6e7631b6d87b90f248e2de4ffe4))



## [4.58.5](https://github.com/Ombi-app/Ombi/compare/v4.58.4...v4.58.5) (2026-04-17)



## [4.58.4](https://github.com/Ombi-app/Ombi/compare/v4.58.3...v4.58.4) (2026-04-17)


### Bug Fixes

* restore TV details hero Request button behavior ([#5396](https://github.com/Ombi-app/Ombi/issues/5396)) ([0804e2b](https://github.com/Ombi-app/Ombi/commit/0804e2b8556e190f70b7d8f48dcdf9c9a49827c0))



## [4.58.3](https://github.com/Ombi-app/Ombi/compare/v4.58.2...v4.58.3) (2026-04-08)


### Bug Fixes

* issue deletion failing due to foreign key constraint on IssueComments ([#5393](https://github.com/Ombi-app/Ombi/issues/5393)) ([bfd4166](https://github.com/Ombi-app/Ombi/commit/bfd4166578df3589a31b624644f35a74750095ce))



## [4.58.2](https://github.com/Ombi-app/Ombi/compare/v4.58.1...v4.58.2) (2026-04-07)



## [4.58.1](https://github.com/Ombi-app/Ombi/compare/v4.58.0...v4.58.1) (2026-04-07)



# [4.58.0](https://github.com/Ombi-app/Ombi/compare/v4.55.7...v4.58.0) (2026-04-06)


### Bug Fixes

* disable font inlining in Angular production build ([713c2fd](https://github.com/Ombi-app/Ombi/commit/713c2fd5e9456efbf6da016db67e4b3364c82fb0))
* extend request cache TTL and add null guards for TV results ([195c989](https://github.com/Ombi-app/Ombi/commit/195c9898ebcae816fed73ff12859b55b67f3def1))
* guard Docker image push to master/develop branches only ([86427e5](https://github.com/Ombi-app/Ombi/commit/86427e57df1cf91dc68a911870939db9a208fae2))
* make discover page processing sequential to fix test failures ([aa087c7](https://github.com/Ombi-app/Ombi/commit/aa087c7b9b860b4c39283b54163c95da83d5b08a))
* move API throttle inside cache factory to avoid contention on cache hits ([4e41ce6](https://github.com/Ombi-app/Ombi/commit/4e41ce6dcf9fc900a193338ac729be56d8ab28ce))
* parallelize discover page API calls and processing for faster load times ([c417eea](https://github.com/Ombi-app/Ombi/commit/c417eeaa68f313a37369726fa4917d4550a7fa71))
* remove SemaphoreSlim throttle - unnecessary given TMDB rate limits ([feee9f8](https://github.com/Ombi-app/Ombi/commit/feee9f8514b07ddd877615eb42beedd470daeef5))
* remove unsupported linux/arm/v7 platform from Docker build ([90d502f](https://github.com/Ombi-app/Ombi/commit/90d502f8c3359d0d09c229f501a6478abe81c230))
* restore missing SearchViewModel using in Emby and Jellyfin rules ([afad1c9](https://github.com/Ombi-app/Ombi/commit/afad1c9890c30cb5483a9b6b8e61e2b96a345eaa))
* restore TransformMovieResultsToResponse to match original code ([5cd43e2](https://github.com/Ombi-app/Ombi/commit/5cd43e282e609be953c5b9527e901111bb9df24b))
* run search rules sequentially to avoid DbContext thread-safety issues ([7172269](https://github.com/Ombi-app/Ombi/commit/7172269d1026a43a8cfcb87a29f1ccfd45bab8fd))
* set PartlyAvailable when fully available with unaired episodes ([783620b](https://github.com/Ombi-app/Ombi/commit/783620bc7ea6b99e75480757ab8cdf6b1622fe62))
* the post path on the requests page for TV ([089eef5](https://github.com/Ombi-app/Ombi/commit/089eef5e30e0e2dc2cdc13d709678c58ad0c0b92))
* **translations:** 🌐 New translations from Crowdin [skip ci] ([cb6e7ce](https://github.com/Ombi-app/Ombi/commit/cb6e7ce96cbe25a9ad02a69d710440d0a032b5b1))
* update actions/checkout to v4 in docker job ([d8c2042](https://github.com/Ombi-app/Ombi/commit/d8c2042e037cbaf73c4064eb57be13cbebbc5066))
* update Dockerfile COPY commands to match current project structure ([3d67329](https://github.com/Ombi-app/Ombi/commit/3d6732919d8208d7552df25f6d4f4e700a825cd1))
* use DateTime.Now.Date consistently in AvailabilityRuleHelper ([59dca57](https://github.com/Ombi-app/Ombi/commit/59dca5799ba1701ae06d5762a23799c7a60495de))


### Features

* add Docker image publishing to CI pipeline ([2268f7b](https://github.com/Ombi-app/Ombi/commit/2268f7b8f4b72001c1821e892d1f43e09af5e4fe))



## [4.55.7](https://github.com/Ombi-app/Ombi/compare/v4.55.6...v4.55.7) (2026-03-01)



## [4.55.6](https://github.com/Ombi-app/Ombi/compare/v4.55.5...v4.55.6) (2026-02-22)


### Bug Fixes

* base url issue [#5343](https://github.com/Ombi-app/Ombi/issues/5343) ([fb39386](https://github.com/Ombi-app/Ombi/commit/fb39386e1615cd2eabb882484b64e6a76485e4cb))



## [4.55.5](https://github.com/Ombi-app/Ombi/compare/v4.55.4...v4.55.5) (2026-02-20)


### Bug Fixes

* **tmdb:** Fix rendering of the movie db page ([a0b84f7](https://github.com/Ombi-app/Ombi/commit/a0b84f74620f7e0b8c33a03fa3cc5f7d6d42ab93))



## [4.55.4](https://github.com/Ombi-app/Ombi/compare/v4.55.3...v4.55.4) (2026-02-20)


### Bug Fixes

* **build:** silence remaining esbuild/sass warnings and remove unused imports ([1915b09](https://github.com/Ombi-app/Ombi/commit/1915b09e557128d43d70cdecb87f38277497bacb))
* **emby/jellyfin:** fix [#5338](https://github.com/Ombi-app/Ombi/issues/5338) ([6217461](https://github.com/Ombi-app/Ombi/commit/62174617bbef0839527c179909cdbe50e90f5955))



## [4.55.3](https://github.com/Ombi-app/Ombi/compare/v4.55.2...v4.55.3) (2026-02-20)


### Performance Improvements

* Improvements to api calls ([6907604](https://github.com/Ombi-app/Ombi/commit/69076047f5ace434b175fa424acd78d87eeeb1de))



## [4.55.2](https://github.com/Ombi-app/Ombi/compare/v4.55.1...v4.55.2) (2026-02-10)



## [4.55.1](https://github.com/Ombi-app/Ombi/compare/v4.55.0...v4.55.1) (2026-02-10)


### Bug Fixes

* **plex:** content sync duplicate key errors ([cefe989](https://github.com/Ombi-app/Ombi/commit/cefe989d4efc9b2a686b50f47479d283992f9267))



# [4.55.0](https://github.com/Ombi-app/Ombi/compare/v4.54.5...v4.55.0) (2026-02-10)


### Features

* Add Ntfy ([dfcea55](https://github.com/Ombi-app/Ombi/commit/dfcea555887efdff4311d2a5734561ab7bbd9380))



## [4.54.5](https://github.com/Ombi-app/Ombi/compare/v4.54.4...v4.54.5) (2026-02-10)



## [4.54.4](https://github.com/Ombi-app/Ombi/compare/v4.54.3...v4.54.4) (2026-02-10)



## [4.54.3](https://github.com/Ombi-app/Ombi/compare/v4.54.2...v4.54.3) (2026-02-10)



## [4.54.2](https://github.com/Ombi-app/Ombi/compare/v4.54.1...v4.54.2) (2026-02-03)


### Bug Fixes

* Add missing using System to EmbyHelper ([bb6300f](https://github.com/Ombi-app/Ombi/commit/bb6300fe984dd8b7d5d3f10e64885301e80693d4))
* Correct EmbyHelper app.emby.media path detection ([9adb2ed](https://github.com/Ombi-app/Ombi/commit/9adb2ed4ef6deae79de1f1f2b5c8d249f9400e24))
* Correct EmbyHelper app.emby.media path detection ([88b5215](https://github.com/Ombi-app/Ombi/commit/88b52159e7582022b7261b79c24359edc8e70da2)), closes [#689](https://github.com/Ombi-app/Ombi/issues/689)
* Correct EmbyHelper app.emby.media path detection ([840d740](https://github.com/Ombi-app/Ombi/commit/840d740cd0860b46b185a82ef4855334b3f48301)), closes [#689](https://github.com/Ombi-app/Ombi/issues/689)
* Correct EmbyHelper app.emby.media path detection ([d16858d](https://github.com/Ombi-app/Ombi/commit/d16858dbbc5e0b1adb2c96fc0e5c6650a7431556))
* SonarrSync now deletes episodes per-series to prevent incomplete cache ([89b8c52](https://github.com/Ombi-app/Ombi/commit/89b8c5255b5f251d1eafc36df32b05fa6488657a)), closes [#5306](https://github.com/Ombi-app/Ombi/issues/5306)
* src/Ombi/ClientApp/package.json & src/Ombi/ClientApp/yarn.lock to reduce vulnerabilities ([e55de4e](https://github.com/Ombi-app/Ombi/commit/e55de4e4e5496bd61d3f80d9f2719b8df04b1d4b))
* **translations:** 🌐 New translations from Crowdin [skip ci] ([cbeb8a3](https://github.com/Ombi-app/Ombi/commit/cbeb8a325e56634695348b2737cd4796138e8342))



## [4.54.1](https://github.com/Ombi-app/Ombi/compare/v4.53.4...v4.54.1) (2026-01-10)


### Bug Fixes

* **availability:** Make sure we check radarr/sonarr in the availability rules for it's prioritization [#5286](https://github.com/Ombi-app/Ombi/issues/5286) ([8af1d67](https://github.com/Ombi-app/Ombi/commit/8af1d678ac5e91b927ddabfad0f2194d8b763ebb))
* src/Ombi/ClientApp/package.json & src/Ombi/ClientApp/yarn.lock to reduce vulnerabilities ([80c96a7](https://github.com/Ombi-app/Ombi/commit/80c96a77c9667fc56b8f8c2d79ce0cc0f75e53f6))
* **translations:** 🌐 New translations from Crowdin [skip ci] ([116775e](https://github.com/Ombi-app/Ombi/commit/116775ecbccafdcb70948f4f464444d370ff2bfb))
* **translations:** 🌐 New translations from Crowdin [skip ci] ([5a561c9](https://github.com/Ombi-app/Ombi/commit/5a561c974c8000cbb361ee35aa0091e1dea91ae2))
* **translations:** 🌐 New translations from Crowdin [skip ci] ([8474267](https://github.com/Ombi-app/Ombi/commit/8474267fbd59e841597f62593db4401792c9f495))
* **translations:** 🌐 New translations from Crowdin [skip ci] ([ff56bce](https://github.com/Ombi-app/Ombi/commit/ff56bce713cc1f3f021cb3de0fd61f4035ec0138))
* **translations:** 🌐 New translations from Crowdin [skip ci] ([3cb52a2](https://github.com/Ombi-app/Ombi/commit/3cb52a27aa39c3972f855ee22307957cfd53609b))
* **translations:** 🌐 New translations from Crowdin [skip ci] ([9446001](https://github.com/Ombi-app/Ombi/commit/94460017111d493e9678a11684d01c239fc97cf9))
* **translations:** 🌐 New translations from Crowdin [skip ci] ([12c6c8a](https://github.com/Ombi-app/Ombi/commit/12c6c8a37d57375dc5520a66bf3cedb9ef5b57c5))
* **translations:** 🌐 New translations from Crowdin [skip ci] ([b16dcef](https://github.com/Ombi-app/Ombi/commit/b16dcef1925ca087cc677873c7abae450f2f1d7f))
* **translations:** 🌐 New translations from Crowdin [skip ci] ([f04cf8d](https://github.com/Ombi-app/Ombi/commit/f04cf8d8ce2d8899fefb2e55c5e5647d1da3ced4))
* **translations:** 🌐 New translations from Crowdin [skip ci] ([f14ea54](https://github.com/Ombi-app/Ombi/commit/f14ea540912bc738d2cacef96a851424867cdb90))
* **translations:** 🌐 New translations from Crowdin [skip ci] ([6ed8ebc](https://github.com/Ombi-app/Ombi/commit/6ed8ebc64bc4418d771f5dde734e9a8048d812a0))
* **translations:** 🌐 New translations from Crowdin [skip ci] ([6aeeafb](https://github.com/Ombi-app/Ombi/commit/6aeeafb02fe8eb9f51de4f69bbda036889f4c226))
* **translations:** 🌐 New translations from Crowdin [skip ci] ([cbf7421](https://github.com/Ombi-app/Ombi/commit/cbf742197286cef05d344112683f0d86c1620f08))
* **translations:** 🌐 New translations from Crowdin [skip ci] ([9c785fb](https://github.com/Ombi-app/Ombi/commit/9c785fb7dcbcb43b26af5aabc8746cccd2c69744))
* **translations:** 🌐 New translations from Crowdin [skip ci] ([32ecec1](https://github.com/Ombi-app/Ombi/commit/32ecec1cdf7b4858c0a37e9588f88cc9e0379bb3))
* **translations:** 🌐 New translations from Crowdin [skip ci] ([7497cf2](https://github.com/Ombi-app/Ombi/commit/7497cf2b6d4c5ca1d8f140d3198b66e9b098030d))
* **translations:** 🌐 New translations from Crowdin [skip ci] ([6d92d48](https://github.com/Ombi-app/Ombi/commit/6d92d4839889417e3fd3b2b95c82133ae4d17f7a))
* **translations:** 🌐 New translations from Crowdin [skip ci] ([3236324](https://github.com/Ombi-app/Ombi/commit/3236324efd0c40c173738fe5fbd68f9f18e638cd))
* **translations:** 🌐 New translations from Crowdin [skip ci] ([2e2aacd](https://github.com/Ombi-app/Ombi/commit/2e2aacd1767f6c6b7571f6d40e6454caa939f4a0))
* **translations:** 🌐 New translations from Crowdin [skip ci] ([c282583](https://github.com/Ombi-app/Ombi/commit/c2825833c17b64b70ba5166ca2d5e34c2a35b783))



# [4.54.0](https://github.com/Ombi-app/Ombi/compare/v4.53.3...v4.54.0) (2026-01-08)



## [4.53.3](https://github.com/Ombi-app/Ombi/compare/v4.53.2...v4.53.3) (2026-01-08)


### Bug Fixes

* reduce cognitive complexity ([acc5bb8](https://github.com/Ombi-app/Ombi/commit/acc5bb8a06950bb9426e99a851824c8dd768de1d))
* remove hard-coded item width for recently requested carousel ([5d79c80](https://github.com/Ombi-app/Ombi/commit/5d79c80462692a6d4d68f1469ec46e0d5f0bb994))
* remove negated condition ([6902895](https://github.com/Ombi-app/Ombi/commit/69028954021e09aaf95797746d24d4a8af754e8c))
* resolve inconsistencies in view at 768px screen width ([7cd4225](https://github.com/Ombi-app/Ombi/commit/7cd42257a333ec6e62ffd603fcd3dac77c9fe4b8))
* window size check ([4fd47c1](https://github.com/Ombi-app/Ombi/commit/4fd47c18b57793303dc4c75c7fd6acb15173e064))


### Features

* centre requested carousel items ([01c4fa9](https://github.com/Ombi-app/Ombi/commit/01c4fa916f5e6cc57cea459ad4300443ba457caa))
* use dynamic scroll sizing for recently requested carousel ([5b0f325](https://github.com/Ombi-app/Ombi/commit/5b0f3252f68d33f93c26b54cdf83780697ed6172))



## [4.53.10](https://github.com/Ombi-app/Ombi/compare/v4.53.8...v4.53.10) (2026-05-30)



## [4.53.8](https://github.com/Ombi-app/Ombi/compare/v4.53.7...v4.53.8) (2026-05-30)



## [4.53.7](https://github.com/Ombi-app/Ombi/compare/v4.53.6...v4.53.7) (2026-05-30)



## [4.53.6](https://github.com/Ombi-app/Ombi/compare/v4.59.5...v4.53.6) (2026-05-20)



## [4.53.5](https://github.com/Ombi-app/Ombi/compare/v4.59.0...v4.53.5) (2026-04-20)


### Bug Fixes

* reset sqlite_sequence after cache table deletes to prevent Int32 overflow ([#5398](https://github.com/Ombi-app/Ombi/issues/5398)) ([02e7c8e](https://github.com/Ombi-app/Ombi/commit/02e7c8e3c013b9c4620c381e143ecbded25f694d)), closes [#5224](https://github.com/Ombi-app/Ombi/issues/5224)



## [4.53.4](https://github.com/Ombi-app/Ombi/compare/v4.54.0...v4.53.4) (2026-01-08)



## [4.47.1](https://github.com/Ombi-app/Ombi/compare/v4.47.0...v4.47.1) (2025-01-05)



## [4.59.5](https://github.com/Ombi-app/Ombi/compare/v4.59.4...v4.59.5) (2026-05-20)


### Bug Fixes

* **http:** enable automatic decompression on OmbiClient ([#5410](https://github.com/Ombi-app/Ombi/issues/5410)) ([a002528](https://github.com/Ombi-app/Ombi/commit/a0025284926ebe41ca9ed730216969396f4978bc))



## [4.59.4](https://github.com/Ombi-app/Ombi/compare/v4.59.3...v4.59.4) (2026-05-14)



## [4.59.3](https://github.com/Ombi-app/Ombi/compare/v4.59.2...v4.59.3) (2026-05-02)



## [4.59.2](https://github.com/Ombi-app/Ombi/compare/v4.59.1...v4.59.2) (2026-04-26)



## [4.59.1](https://github.com/Ombi-app/Ombi/compare/v4.53.5...v4.59.1) (2026-04-21)


### Bug Fixes

* **plex:** migrate legacy numeric provider ids during watchlist import ([#5400](https://github.com/Ombi-app/Ombi/issues/5400)) ([fa6d304](https://github.com/Ombi-app/Ombi/commit/fa6d304a0329d7e3493aee9078046a6a87737241))
* **plex:** skip watchlist target when username collision is detected ([#5403](https://github.com/Ombi-app/Ombi/issues/5403)) ([90b386a](https://github.com/Ombi-app/Ombi/commit/90b386a38360b16b97da59fc1f50bf613d866b93))



# [4.59.0](https://github.com/Ombi-app/Ombi/compare/v4.58.5...v4.59.0) (2026-04-20)


### Features

* add auto-update settings UI and improve updater configuration ([#1460](https://github.com/Ombi-app/Ombi/issues/1460)) ([#5394](https://github.com/Ombi-app/Ombi/issues/5394)) ([ba9f972](https://github.com/Ombi-app/Ombi/commit/ba9f9727e527e6e7631b6d87b90f248e2de4ffe4))



## [4.58.5](https://github.com/Ombi-app/Ombi/compare/v4.58.4...v4.58.5) (2026-04-17)



## [4.58.4](https://github.com/Ombi-app/Ombi/compare/v4.58.3...v4.58.4) (2026-04-17)


### Bug Fixes

* restore TV details hero Request button behavior ([#5396](https://github.com/Ombi-app/Ombi/issues/5396)) ([0804e2b](https://github.com/Ombi-app/Ombi/commit/0804e2b8556e190f70b7d8f48dcdf9c9a49827c0))



## [4.58.3](https://github.com/Ombi-app/Ombi/compare/v4.58.2...v4.58.3) (2026-04-08)


### Bug Fixes

* issue deletion failing due to foreign key constraint on IssueComments ([#5393](https://github.com/Ombi-app/Ombi/issues/5393)) ([bfd4166](https://github.com/Ombi-app/Ombi/commit/bfd4166578df3589a31b624644f35a74750095ce))



## [4.58.2](https://github.com/Ombi-app/Ombi/compare/v4.58.1...v4.58.2) (2026-04-07)



## [4.58.1](https://github.com/Ombi-app/Ombi/compare/v4.58.0...v4.58.1) (2026-04-07)



# [4.58.0](https://github.com/Ombi-app/Ombi/compare/v4.55.7...v4.58.0) (2026-04-06)


### Bug Fixes

* disable font inlining in Angular production build ([713c2fd](https://github.com/Ombi-app/Ombi/commit/713c2fd5e9456efbf6da016db67e4b3364c82fb0))
* extend request cache TTL and add null guards for TV results ([195c989](https://github.com/Ombi-app/Ombi/commit/195c9898ebcae816fed73ff12859b55b67f3def1))
* guard Docker image push to master/develop branches only ([86427e5](https://github.com/Ombi-app/Ombi/commit/86427e57df1cf91dc68a911870939db9a208fae2))
* make discover page processing sequential to fix test failures ([aa087c7](https://github.com/Ombi-app/Ombi/commit/aa087c7b9b860b4c39283b54163c95da83d5b08a))
* move API throttle inside cache factory to avoid contention on cache hits ([4e41ce6](https://github.com/Ombi-app/Ombi/commit/4e41ce6dcf9fc900a193338ac729be56d8ab28ce))
* parallelize discover page API calls and processing for faster load times ([c417eea](https://github.com/Ombi-app/Ombi/commit/c417eeaa68f313a37369726fa4917d4550a7fa71))
* remove SemaphoreSlim throttle - unnecessary given TMDB rate limits ([feee9f8](https://github.com/Ombi-app/Ombi/commit/feee9f8514b07ddd877615eb42beedd470daeef5))
* remove unsupported linux/arm/v7 platform from Docker build ([90d502f](https://github.com/Ombi-app/Ombi/commit/90d502f8c3359d0d09c229f501a6478abe81c230))
* restore missing SearchViewModel using in Emby and Jellyfin rules ([afad1c9](https://github.com/Ombi-app/Ombi/commit/afad1c9890c30cb5483a9b6b8e61e2b96a345eaa))
* restore TransformMovieResultsToResponse to match original code ([5cd43e2](https://github.com/Ombi-app/Ombi/commit/5cd43e282e609be953c5b9527e901111bb9df24b))
* run search rules sequentially to avoid DbContext thread-safety issues ([7172269](https://github.com/Ombi-app/Ombi/commit/7172269d1026a43a8cfcb87a29f1ccfd45bab8fd))
* set PartlyAvailable when fully available with unaired episodes ([783620b](https://github.com/Ombi-app/Ombi/commit/783620bc7ea6b99e75480757ab8cdf6b1622fe62))
* the post path on the requests page for TV ([089eef5](https://github.com/Ombi-app/Ombi/commit/089eef5e30e0e2dc2cdc13d709678c58ad0c0b92))
* **translations:** 🌐 New translations from Crowdin [skip ci] ([cb6e7ce](https://github.com/Ombi-app/Ombi/commit/cb6e7ce96cbe25a9ad02a69d710440d0a032b5b1))
* update actions/checkout to v4 in docker job ([d8c2042](https://github.com/Ombi-app/Ombi/commit/d8c2042e037cbaf73c4064eb57be13cbebbc5066))
* update Dockerfile COPY commands to match current project structure ([3d67329](https://github.com/Ombi-app/Ombi/commit/3d6732919d8208d7552df25f6d4f4e700a825cd1))
* use DateTime.Now.Date consistently in AvailabilityRuleHelper ([59dca57](https://github.com/Ombi-app/Ombi/commit/59dca5799ba1701ae06d5762a23799c7a60495de))


### Features

* add Docker image publishing to CI pipeline ([2268f7b](https://github.com/Ombi-app/Ombi/commit/2268f7b8f4b72001c1821e892d1f43e09af5e4fe))



## [4.55.7](https://github.com/Ombi-app/Ombi/compare/v4.55.6...v4.55.7) (2026-03-01)



## [4.55.6](https://github.com/Ombi-app/Ombi/compare/v4.55.5...v4.55.6) (2026-02-22)


### Bug Fixes

* base url issue [#5343](https://github.com/Ombi-app/Ombi/issues/5343) ([fb39386](https://github.com/Ombi-app/Ombi/commit/fb39386e1615cd2eabb882484b64e6a76485e4cb))



## [4.55.5](https://github.com/Ombi-app/Ombi/compare/v4.55.4...v4.55.5) (2026-02-20)


### Bug Fixes

* **tmdb:** Fix rendering of the movie db page ([a0b84f7](https://github.com/Ombi-app/Ombi/commit/a0b84f74620f7e0b8c33a03fa3cc5f7d6d42ab93))



## [4.55.4](https://github.com/Ombi-app/Ombi/compare/v4.55.3...v4.55.4) (2026-02-20)


### Bug Fixes

* **build:** silence remaining esbuild/sass warnings and remove unused imports ([1915b09](https://github.com/Ombi-app/Ombi/commit/1915b09e557128d43d70cdecb87f38277497bacb))
* **emby/jellyfin:** fix [#5338](https://github.com/Ombi-app/Ombi/issues/5338) ([6217461](https://github.com/Ombi-app/Ombi/commit/62174617bbef0839527c179909cdbe50e90f5955))



## [4.55.3](https://github.com/Ombi-app/Ombi/compare/v4.55.2...v4.55.3) (2026-02-20)


### Performance Improvements

* Improvements to api calls ([6907604](https://github.com/Ombi-app/Ombi/commit/69076047f5ace434b175fa424acd78d87eeeb1de))



## [4.55.2](https://github.com/Ombi-app/Ombi/compare/v4.55.1...v4.55.2) (2026-02-10)



## [4.55.1](https://github.com/Ombi-app/Ombi/compare/v4.55.0...v4.55.1) (2026-02-10)


### Bug Fixes

* **plex:** content sync duplicate key errors ([cefe989](https://github.com/Ombi-app/Ombi/commit/cefe989d4efc9b2a686b50f47479d283992f9267))



# [4.55.0](https://github.com/Ombi-app/Ombi/compare/v4.54.5...v4.55.0) (2026-02-10)


### Features

* Add Ntfy ([dfcea55](https://github.com/Ombi-app/Ombi/commit/dfcea555887efdff4311d2a5734561ab7bbd9380))



## [4.54.5](https://github.com/Ombi-app/Ombi/compare/v4.54.4...v4.54.5) (2026-02-10)



## [4.54.4](https://github.com/Ombi-app/Ombi/compare/v4.54.3...v4.54.4) (2026-02-10)



## [4.54.3](https://github.com/Ombi-app/Ombi/compare/v4.54.2...v4.54.3) (2026-02-10)



## [4.54.2](https://github.com/Ombi-app/Ombi/compare/v4.54.1...v4.54.2) (2026-02-03)


### Bug Fixes

* Add missing using System to EmbyHelper ([bb6300f](https://github.com/Ombi-app/Ombi/commit/bb6300fe984dd8b7d5d3f10e64885301e80693d4))
* Correct EmbyHelper app.emby.media path detection ([9adb2ed](https://github.com/Ombi-app/Ombi/commit/9adb2ed4ef6deae79de1f1f2b5c8d249f9400e24))
* Correct EmbyHelper app.emby.media path detection ([88b5215](https://github.com/Ombi-app/Ombi/commit/88b52159e7582022b7261b79c24359edc8e70da2)), closes [#689](https://github.com/Ombi-app/Ombi/issues/689)
* Correct EmbyHelper app.emby.media path detection ([840d740](https://github.com/Ombi-app/Ombi/commit/840d740cd0860b46b185a82ef4855334b3f48301)), closes [#689](https://github.com/Ombi-app/Ombi/issues/689)
* Correct EmbyHelper app.emby.media path detection ([d16858d](https://github.com/Ombi-app/Ombi/commit/d16858dbbc5e0b1adb2c96fc0e5c6650a7431556))
* SonarrSync now deletes episodes per-series to prevent incomplete cache ([89b8c52](https://github.com/Ombi-app/Ombi/commit/89b8c5255b5f251d1eafc36df32b05fa6488657a)), closes [#5306](https://github.com/Ombi-app/Ombi/issues/5306)
* src/Ombi/ClientApp/package.json & src/Ombi/ClientApp/yarn.lock to reduce vulnerabilities ([e55de4e](https://github.com/Ombi-app/Ombi/commit/e55de4e4e5496bd61d3f80d9f2719b8df04b1d4b))
* **translations:** 🌐 New translations from Crowdin [skip ci] ([cbeb8a3](https://github.com/Ombi-app/Ombi/commit/cbeb8a325e56634695348b2737cd4796138e8342))



## [4.54.1](https://github.com/Ombi-app/Ombi/compare/v4.53.4...v4.54.1) (2026-01-10)


### Bug Fixes

* **availability:** Make sure we check radarr/sonarr in the availability rules for it's prioritization [#5286](https://github.com/Ombi-app/Ombi/issues/5286) ([8af1d67](https://github.com/Ombi-app/Ombi/commit/8af1d678ac5e91b927ddabfad0f2194d8b763ebb))
* src/Ombi/ClientApp/package.json & src/Ombi/ClientApp/yarn.lock to reduce vulnerabilities ([80c96a7](https://github.com/Ombi-app/Ombi/commit/80c96a77c9667fc56b8f8c2d79ce0cc0f75e53f6))
* **translations:** 🌐 New translations from Crowdin [skip ci] ([116775e](https://github.com/Ombi-app/Ombi/commit/116775ecbccafdcb70948f4f464444d370ff2bfb))
* **translations:** 🌐 New translations from Crowdin [skip ci] ([5a561c9](https://github.com/Ombi-app/Ombi/commit/5a561c974c8000cbb361ee35aa0091e1dea91ae2))
* **translations:** 🌐 New translations from Crowdin [skip ci] ([8474267](https://github.com/Ombi-app/Ombi/commit/8474267fbd59e841597f62593db4401792c9f495))
* **translations:** 🌐 New translations from Crowdin [skip ci] ([ff56bce](https://github.com/Ombi-app/Ombi/commit/ff56bce713cc1f3f021cb3de0fd61f4035ec0138))
* **translations:** 🌐 New translations from Crowdin [skip ci] ([3cb52a2](https://github.com/Ombi-app/Ombi/commit/3cb52a27aa39c3972f855ee22307957cfd53609b))
* **translations:** 🌐 New translations from Crowdin [skip ci] ([9446001](https://github.com/Ombi-app/Ombi/commit/94460017111d493e9678a11684d01c239fc97cf9))
* **translations:** 🌐 New translations from Crowdin [skip ci] ([12c6c8a](https://github.com/Ombi-app/Ombi/commit/12c6c8a37d57375dc5520a66bf3cedb9ef5b57c5))
* **translations:** 🌐 New translations from Crowdin [skip ci] ([b16dcef](https://github.com/Ombi-app/Ombi/commit/b16dcef1925ca087cc677873c7abae450f2f1d7f))
* **translations:** 🌐 New translations from Crowdin [skip ci] ([f04cf8d](https://github.com/Ombi-app/Ombi/commit/f04cf8d8ce2d8899fefb2e55c5e5647d1da3ced4))
* **translations:** 🌐 New translations from Crowdin [skip ci] ([f14ea54](https://github.com/Ombi-app/Ombi/commit/f14ea540912bc738d2cacef96a851424867cdb90))
* **translations:** 🌐 New translations from Crowdin [skip ci] ([6ed8ebc](https://github.com/Ombi-app/Ombi/commit/6ed8ebc64bc4418d771f5dde734e9a8048d812a0))
* **translations:** 🌐 New translations from Crowdin [skip ci] ([6aeeafb](https://github.com/Ombi-app/Ombi/commit/6aeeafb02fe8eb9f51de4f69bbda036889f4c226))
* **translations:** 🌐 New translations from Crowdin [skip ci] ([cbf7421](https://github.com/Ombi-app/Ombi/commit/cbf742197286cef05d344112683f0d86c1620f08))
* **translations:** 🌐 New translations from Crowdin [skip ci] ([9c785fb](https://github.com/Ombi-app/Ombi/commit/9c785fb7dcbcb43b26af5aabc8746cccd2c69744))
* **translations:** 🌐 New translations from Crowdin [skip ci] ([32ecec1](https://github.com/Ombi-app/Ombi/commit/32ecec1cdf7b4858c0a37e9588f88cc9e0379bb3))
* **translations:** 🌐 New translations from Crowdin [skip ci] ([7497cf2](https://github.com/Ombi-app/Ombi/commit/7497cf2b6d4c5ca1d8f140d3198b66e9b098030d))
* **translations:** 🌐 New translations from Crowdin [skip ci] ([6d92d48](https://github.com/Ombi-app/Ombi/commit/6d92d4839889417e3fd3b2b95c82133ae4d17f7a))
* **translations:** 🌐 New translations from Crowdin [skip ci] ([3236324](https://github.com/Ombi-app/Ombi/commit/3236324efd0c40c173738fe5fbd68f9f18e638cd))
* **translations:** 🌐 New translations from Crowdin [skip ci] ([2e2aacd](https://github.com/Ombi-app/Ombi/commit/2e2aacd1767f6c6b7571f6d40e6454caa939f4a0))
* **translations:** 🌐 New translations from Crowdin [skip ci] ([c282583](https://github.com/Ombi-app/Ombi/commit/c2825833c17b64b70ba5166ca2d5e34c2a35b783))



# [4.54.0](https://github.com/Ombi-app/Ombi/compare/v4.53.3...v4.54.0) (2026-01-08)



## [4.53.3](https://github.com/Ombi-app/Ombi/compare/v4.53.2...v4.53.3) (2026-01-08)


### Bug Fixes

* reduce cognitive complexity ([acc5bb8](https://github.com/Ombi-app/Ombi/commit/acc5bb8a06950bb9426e99a851824c8dd768de1d))
* remove hard-coded item width for recently requested carousel ([5d79c80](https://github.com/Ombi-app/Ombi/commit/5d79c80462692a6d4d68f1469ec46e0d5f0bb994))
* remove negated condition ([6902895](https://github.com/Ombi-app/Ombi/commit/69028954021e09aaf95797746d24d4a8af754e8c))
* resolve inconsistencies in view at 768px screen width ([7cd4225](https://github.com/Ombi-app/Ombi/commit/7cd42257a333ec6e62ffd603fcd3dac77c9fe4b8))
* window size check ([4fd47c1](https://github.com/Ombi-app/Ombi/commit/4fd47c18b57793303dc4c75c7fd6acb15173e064))


### Features

* centre requested carousel items ([01c4fa9](https://github.com/Ombi-app/Ombi/commit/01c4fa916f5e6cc57cea459ad4300443ba457caa))
* use dynamic scroll sizing for recently requested carousel ([5b0f325](https://github.com/Ombi-app/Ombi/commit/5b0f3252f68d33f93c26b54cdf83780697ed6172))



## [4.53.5](https://github.com/Ombi-app/Ombi/compare/v4.59.0...v4.53.5) (2026-04-20)


### Bug Fixes

* reset sqlite_sequence after cache table deletes to prevent Int32 overflow ([#5398](https://github.com/Ombi-app/Ombi/issues/5398)) ([02e7c8e](https://github.com/Ombi-app/Ombi/commit/02e7c8e3c013b9c4620c381e143ecbded25f694d)), closes [#5224](https://github.com/Ombi-app/Ombi/issues/5224)



## [4.53.4](https://github.com/Ombi-app/Ombi/compare/v4.54.0...v4.53.4) (2026-01-08)



## [4.47.1](https://github.com/Ombi-app/Ombi/compare/v4.47.0...v4.47.1) (2025-01-05)



# [4.59.0](https://github.com/Ombi-app/Ombi/compare/v4.58.5...v4.59.0) (2026-04-20)


### Features

* add auto-update settings UI and improve updater configuration ([#1460](https://github.com/Ombi-app/Ombi/issues/1460)) ([#5394](https://github.com/Ombi-app/Ombi/issues/5394)) ([ba9f972](https://github.com/Ombi-app/Ombi/commit/ba9f9727e527e6e7631b6d87b90f248e2de4ffe4))



## [4.58.5](https://github.com/Ombi-app/Ombi/compare/v4.58.4...v4.58.5) (2026-04-17)



## [4.58.4](https://github.com/Ombi-app/Ombi/compare/v4.58.3...v4.58.4) (2026-04-17)


### Bug Fixes

* restore TV details hero Request button behavior ([#5396](https://github.com/Ombi-app/Ombi/issues/5396)) ([0804e2b](https://github.com/Ombi-app/Ombi/commit/0804e2b8556e190f70b7d8f48dcdf9c9a49827c0))



## [4.58.3](https://github.com/Ombi-app/Ombi/compare/v4.58.2...v4.58.3) (2026-04-08)


### Bug Fixes

* issue deletion failing due to foreign key constraint on IssueComments ([#5393](https://github.com/Ombi-app/Ombi/issues/5393)) ([bfd4166](https://github.com/Ombi-app/Ombi/commit/bfd4166578df3589a31b624644f35a74750095ce))



## [4.58.2](https://github.com/Ombi-app/Ombi/compare/v4.58.1...v4.58.2) (2026-04-07)



