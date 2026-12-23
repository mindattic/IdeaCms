---
codex: 1
project: IdeaCms
code: IDEA
layer: stories
status: living
updated: 2026-10-03
---
<!-- GENERATED from MindAttic.Tickets/data/Tickets.db by `tickets db render`. Do not edit: this file is rewritten from the database; change stories and tickets with the tickets CLI. -->

# IdeaCms — User Stories

> ✅ done (shipped & tested) · 🟡 partial · ⬜ planned. Every ✅ cites the test that proves it. Test
> tokens name NUnit fixtures in `src/MindAttic.Ideas.Tests` unless noted. Build/test evidence: see
> [BIBLE §6](BIBLE.md#M.IDEA-§6).
>
> Personas: **Author** (an admin who writes pages), **Operator** (installs/manages `.idea` packages and
> sites), **Visitor** (reads a rendered page), **Citizen-Dev** (builds first-party content in `library/`),
> **Maintainer** (builds and deploys the engine).

## Epic A — Authoring & rendering a page

- **IDEA-US-A1 ✅** As an Author, I can place a `<Kind.Key />` tag (optionally `data-version="n"`) in
  free-form markup and have it resolve to the right citizen, so I compose without zones. *Given a body
  with citizen tags, When the reference parser runs, Then dotted, short-form and kind-attribute tags
  parse to the right `(Kind,Key,Version)`; an unknown kind never becomes a Page reference; any stored
  brace token is migrated to a tag.* *(verified by
  `RenderGuardTests.TryParseTag_ShortForm_WithVersionAndDottedKey`,
  `RenderGuardTests.Parse_DottedTag_CollectedWithCorrectKind`,
  `RenderGuardTests.Parse_PascalTag_WithUnrecognisedKind_StillDefaultsToComponent`,
  `LegacyTokenMigrationTests`.)* See [BIBLE §4.4](BIBLE.md#M.IDEA-§4.4).
- **IDEA-US-A2 ✅** As a Visitor, a code-page `<CmsInclude>` and a data-page tag render **identically** for
  Resolved/Missing/Disabled outcomes, so the authoring path doesn't change behavior.
  *(verified by `CmsIncludeParityTests.CmsInclude_MatchesDataPageInclude`.)*
- **IDEA-US-A3 ✅** As an Author with the `Cms.AuthorRawMarkup` claim, my page is stamped `Author` trust at
  **write time** (without it, `Untrusted`), and my deliberate JavaScript runs from the Page JS field.
  *Given a save, When the writer holds/doesn't hold the claim, Then `BodyTrust` is Author/Untrusted and
  the author Uid is captured (truncated to 64).* *(verified by
  `PageAuthoringTests.Stamp_WithClaim_IsAuthor_AndCapturesUid`, `Stamp_WithoutClaim_IsUntrusted`,
  `Stamp_TruncatesUidTo64`.)* See [M.IDEA-LAW-5](BIBLE.md#M.IDEA-LAW-5).
- **IDEA-US-A4 ✅** As a Visitor, every page body is sanitized before it renders: no script, handler,
  executable URL, frame, form or style element survives at any trust level; Author pages keep their
  citizen tags and settings, Untrusted pages keep none. *(verified by `RawContentGateTests`:
  `Author_ScriptStyleHandlersAndFrames_AreStripped`,
  `Author_KeepsCitizenTagsAndTheirSettings_ButNotHandlersOrScriptUrls`,
  `Author_KeepsSanitizedInlineStyleAndCustomProperties`, `Untrusted_DropsCitizenTags`,
  `Untrusted_StripsScriptTag`, `Untrusted_NeutralizesJavascriptUri`;
  `RawTextElementFrameTests.FreeFormPage_EmitsStyleAndScriptAsSingleMarkupFrames`.)* See
  [BIBLE §4.6](BIBLE.md#M.IDEA-§4.6).
- **IDEA-US-A5 ✅** As an Author, I can CRUD pages with soft-delete and publish/enable under the Admin
  policy. *(verified by `PageAdminServiceTests`, `AdminServiceContractTests`.)*
- **IDEA-US-A6 ✅** As a Visitor, the seeded **Frontpage** Data page renders its library components through
  its theme; the seed creates it, migrates a stock compiled copy to the Data page, and never overwrites an
  admin-authored one. *(verified by `SeededPageRenderTests`:
  `SeedBodyTags_ParseToCorrectKind_FloatingVersion`, `FrontpageBody_AllSeedTokens_ParseFromTheRealSeededPage`,
  `Seed_MigratesStockCodeFrontpage_ToDataPage_ButNeverAnAdminPage`,
  `SeedBody_InstalledTabsComponent_ExpandsToResolvedFrame`.)*
- **IDEA-US-A7 ✅** As a Visitor, navigating to the application with **no route** forwards me to the
  site's front page: the Site-scope `page.frontpage` setting, else the Host-scope one (default
  `frontpage`); the stock home page is soft-disabled by the seed. *(verified by
  `SeededPageRenderTests.Seed_SoftDisablesStockHomePage_AndNeverAnEditedOne`; the forward observed live —
  `GET /` → 302 → `/frontpage`.)*

## Epic B — Versioning, lifecycle & history

- **IDEA-US-B1 ✅** As an Author, I pin a version (`data-version="3"`) or float to the highest enabled
  version (omit it), so I juggle versions only when I care. *(verified by
  `ContentCatalogTests.FindLatest_StillPicksTheHighestVersion`,
  `PageAssetCollectorTests.PinnedVersion_ResolvesViaFind_FloatingResolvesToHighest`.)*
- **IDEA-US-B2 ✅** As an Operator, I cannot delete a version while any page pins it (body tag, `uses[]`,
  theme pin or `ActivePluginsJson`); a floating reference blocks only when deleting would orphan it.
  *(verified by `ContentLifecycleServiceTests`: `PinnedVersion_AlwaysBlocks_AndListsSlug`,
  `FloatingReference_BlocksOnlyWhenItWouldOrphan`, `DisabledOrUnpublishedPage_IsNotABlockingReference`,
  `ActivePluginsJson_VersionedPin_BlocksDeletion`, `ThemePin_Blocks_AndThemeFloatFollowsOrphanRule`; and
  `UsesDeclarationTests.DeleteGuard_BlocksDeletingAComponentACompiledPagePins`.)* See
  [HOUSE-LAW-2](../../MindAttic.HouseRules.md#HOUSE-LAW-2).
- **IDEA-US-B3 ✅** As an Operator, disabling a content version reloads the catalog so the tag then
  resolves as Disabled. *(verified by
  `ContentLifecycleServiceTests.SetEnabledFalse_ReloadsCatalog_SoResolveTagReportsDisabled`.)*
- **IDEA-US-B4 ✅** As an Operator, the EF model guards reserved columns and a delete-guard projection, so
  integrity holds at the data layer. *(verified by `CmsModelGuardTests`.)*
- **IDEA-US-B5 ✅** As an Operator, I can inspect and roll back to any prior page state via temporal
  history in the Admin Page History panel. *(verified by `PageHistoryServiceTests`:
  `RestoreAsync_CopiesSnapshotContentFields_OntoCurrentPage`, `RestoreAsync_ReStampsTrust_FromRestoringUserClaims`,
  `RestoreAsync_NonAdminUser_StampsUntrusted`, `RestoreAsync_UnknownPage_ReturnsFalse`; and the live
  `PageHistorySqlServerTests.GetHistoryAsync_OnSqlServer_ReturnsOrderedTemporalVersions` ([Explicit],
  LocalDB).)*

## Epic C — Degradation & the Admin Inbox

- **IDEA-US-C1 ✅** As an Operator, a missing/disabled dependency raises a deduped Admin Inbox message that
  collapses recurrences and reopens after resolution. *(verified by `AdminInboxServiceTests`:
  `RaiseAsync_SameDedupKey_CollapsesToOneRow`, `RaiseAsync_AfterResolve_ReopensToNew`,
  `UnreadCount_CountsOnlyNew`.)*
- **IDEA-US-C2 ✅** As a Visitor, the render thread never throws on a bad reference — it degrades to a
  placeholder that links to `/admin/upload?missing=<reference>` and fire-and-forgets the alert.
  *(verified by `RenderGuardTests`: `MissingInclude_RendersPlaceholder_AndRaisesOneMissingAlert`,
  `DisabledInclude_RendersPlaceholder_AndRaisesOneDisabledAlert`,
  `MissingPlaceholder_LinksToAdminUpload_WithTheMissingKey`.)* See [M.IDEA-LAW-7](BIBLE.md#M.IDEA-LAW-7).

## Epic D — The `.idea` package & install

- **IDEA-US-D1 ✅** As a Citizen-Dev, the `.idea` manifest kernel reads and validates with explicit errors,
  rejecting host assemblies in `bin/` and retired categories. *(verified by `ManifestReaderTests`,
  `ManifestValidatorTests`, `IdeaArchiveReaderTests`.)*
- **IDEA-US-D2 ✅** As a Citizen-Dev, packing is reflection-only and lossless/forward-compatible, with
  SHA-256 integrity and a zip-slip-guarded reader. *(verified by `PackerTests`, `ManifestAssetPackerTests`,
  `Sha256HasherTests`, `PackageExtractorTests`.)* See [HOUSE-LAW-5](../../MindAttic.HouseRules.md#HOUSE-LAW-5).
- **IDEA-US-D3 ✅** As an Operator, the whole-number version/collision resolver picks the active version,
  refuses downgrades, and refuses a compiled-citizen collision without confirmation. *(verified by
  `PackageVersionResolverTests`.)*
- **IDEA-US-D4 ✅** As an Operator, installing a `.idea` is idempotent: it registers the `InstalledPackage`
  row + a mirrored catalog row, retains prior versions on upgrade, soft-disables, and reloads the catalog.
  *(verified by `PackageInstallServiceTests`, `SeedOnInstallTests`.)*
- **IDEA-US-D5 ✅** As an Operator, a package blob is kept verbatim in a blob store for re-share/rollback.
  *(verified by `LocalFilePackageBlobStoreTests`.)*
- **IDEA-US-D6 ✅** As an Operator, a local folder source discovers packable `.idea` candidates.
  *(verified by `LocalFolderPackageSourceTests`.)*
- **IDEA-US-D7 ✅** As an Operator, only a `.idea` signed by the host-trusted certificate installs, whatever
  path its bytes took. *(verified by `PackageSignerTests`; `PackageInstallServiceTests`:
  `Install_UnsignedPackage_ThrowsPackageSignatureException_NoRowsWritten`,
  `Install_TamperedPackage_ThrowsPackageSignatureException_NoRowsWritten`,
  `Install_UntrustedSigner_ThrowsPackageSignatureException`; `VaultPackageSigningTrustTests`.)* See
  [M.IDEA-LAW-10](BIBLE.md#M.IDEA-LAW-10).
- **IDEA-US-D8 ✅** As an Operator, re-publishing the same version with different content is a conflict I
  am told about, not a silent no-op, while a re-sign of unchanged content is a no-op. *(verified by
  `PackageInstallServiceTests.Install_HashConflict_ThrowsInstallException_AndRaisesAdminInboxAlert`,
  `PackageInstallServiceTests.Install_SameVersion_SameContent_ReSignedDifferently_IsStillANoOp`,
  `PackageVersionResolverTests.SameVersion_DifferentHash_IsAConflict_NotANoOp`.)*
- **IDEA-US-D9 ✅** As an Operator, a package whose `requires[]` is unmet, or whose `minHostVersion` exceeds
  the host, is refused with nothing written. *(verified by
  `PackageInstallServiceTests.Requires_Missing_ThrowsInstallException_NoRowsWritten`,
  `PackageInstallServiceTests.Requires_AllPresent_InstallSucceeds`, `ManifestValidatorTests`.)*
- **IDEA-US-D10 ✅** As an Operator, an `.idealist` entry not present locally is fetched from a NuGet feed
  (`MindAttic.Ideas.{Category}.{Key}` at `{n}.0.0`) and cached. *(verified by
  `NuGetIdeaListPackageResolverTests` against a fake fetcher; the live GitHub Packages fetch is not
  automated.)*

## Epic E — Runtime load & asset cascade

- **IDEA-US-E1 ✅** As an Operator, a `.idea` citizen loads through a per-package collectible ALC; host
  types unify by reference identity and others delegate to the default resolver. *(verified by
  `AlcAwareTypeResolverTests`, `CmsPackageLoadContextTests`.)* See [M.IDEA-LAW-6](BIBLE.md#M.IDEA-LAW-6).
- **IDEA-US-E2 ✅** As an Author, a page's citizen css/scripts are ordered, deduped, and hoisted into
  `<head>`, fed by the manifest→`Extra` data path. *(verified by `PageAssetCollectorTests`,
  `AssetDataPathTests.Install_Then_Reload_SurfacesManifestCssScripts_OntoDescriptorExtra`,
  `UsesDeclarationTests.Collect_FromUses_HoistsReferencedCitizenAssets`.)*
- **IDEA-US-E3 ✅** As a Citizen-Dev, a `[Uses]`/`uses[]` declaration parses (bare floats, pinned,
  case-insensitive kind, rejects malformed) and drives hoisting + the delete-guard. *(verified by
  `UsesDeclarationTests.TryParseUse_BareKey_FloatsToLatest`, `UsesDeclarationTests.TryParseUse_RejectsMalformed`.)*
- **IDEA-US-E4 ✅** As an Operator, a corrupt manifest during reload doesn't abort the reload — it leaves
  that descriptor's `Extra` null. *(verified by `AssetDataPathTests.CorruptManifestJson_DoesNotAbortReload_LeavesThatExtraNull`.)*
- **IDEA-US-E5 ✅** As an Author, tiers win by cascade layer — Global → Theme → Page → Component — so I never
  need `!important` to beat a lower tier, and a Component keeps its own look on any page. *(verified by
  `CmsHeadCssLayerTests.LayerOrderStatement_IsEmittedOnceAndFirst_EvenWhenAllTiersAreEmpty`,
  `CmsHeadCssLayerTests.ComponentLayer_IsDeclaredAfterPageLayer_SoComponentWinsPrecedence`,
  `FreeFormPageCssTests`.)* See [M.IDEA-LAW-4](BIBLE.md#M.IDEA-LAW-4).
- **IDEA-US-E6 ✅** As an Author, saving Untrusted page CSS collapses same-selector duplicate blocks into one
  without touching anything else, and I am warned about a shorthand that overrides some of its longhands.
  *(verified by `CssConflictMergerTests`, `CssShorthandLinterTests`.)*

## Epic F — Admin, CLI and authoring tools

- **IDEA-US-F1 ✅** As an Operator, the `ma-idea` CLI can pack / inspect / list / install / verify / sign /
  nupkg. *(CLI in `src/MindAttic.Ideas.Sdk`; pack/validate/sign paths covered by `PackerTests`,
  `ManifestValidatorTests`, `PackageSignerTests`, `ArgParserTests`.)*
- **IDEA-US-F2 ✅** As an Operator, the Admin can enable/disable/guarded-delete content definitions and
  triage the Admin Inbox under the Admin policy. *(verified by `AdminServiceContractTests`,
  `UsersAdminContractTests`, `IdeasClaimsAugmentorTests`.)*
- **IDEA-US-F3 ✅** As an Author, I have a theme picker, a component palette, an Assets panel and a
  Packages panel (installed blobs with content hash and admin-protected download); roles are managed at
  `/users`. *(verified by `AdminAssignmentTests`: `PluginToken_PinnedVersion_ParsesBack`,
  `ThemeToken_PinnedVersion_ParsesBack`, `CatalogFilter_Theme_ReturnsOnlyThemes`,
  `CatalogFilter_Plugin_ReturnsOnlyPlugins`; `PackageRegistryServiceTests`.)*
- **IDEA-US-F4 ✅** As an Operator, I sign in via **MindAttic.Authentication**; the Admin role carries the
  `Cms.AuthorRawMarkup` claim. *(verified by `IdeasClaimsAugmentorTests`, `CmsDbContextAuthModelTests`;
  see [HOUSE-LAW-7](../../MindAttic.HouseRules.md#HOUSE-LAW-7).)*
- **IDEA-US-F5 ✅** As a Visitor, a real packed `.idea` renders end-to-end through the running host.
  *(verified by `RenderPipelineTests`: `Install_ThenReload_ThenExpand_ProducesResolvedFrame`,
  `Install_ThenExpand_UnknownToken_ProducesMissingFrame`; live renders serve `/_ideas/...` mounts with
  zero placeholders.)*
- **IDEA-US-F6 ✅** As a Citizen-Dev, a compiled citizen's declared `StylesheetUrls`/`ScriptUrls` are
  harvested into `<head>` through the same `PageAssetCollector` path as package citizens. *(verified by
  `PageAssetsTests`: `CompiledPlugin_AllAssetsOf_HarvestsViaActivator`,
  `CompiledPlugin_UnresolvableType_ReturnsEmpty`, `PackagePlugin_AllAssetsOf_DelegatesToMountedManifestAssets`.)*
- **IDEA-US-F7 ✅** As an Operator, official content lives in the first-party library and standalone
  frontends collapse into Pages: mindattic.com is the `frontpage` Data page and Legion.Frontend is the
  `personas` page, whose body is one `<Component.LegionPersonas />` tag. *(verified by
  `SeededPageRenderTests.Seed_CreatesPersonasPage_CollapsingLegionFrontendIntoOneToken`; `/personas` and
  `/frontpage` render live with zero placeholders.)*
- **IDEA-US-F8 ✅** As an Author, I edit pages with **Monaco** and catalog-driven completion of citizen
  tags; tag attributes bind to typed `[Parameter]`s. *(verified by `MonacoEditorTokenTests`:
  `IntelliSenseTag_ParsesBackViaIncludeReferenceParser`,
  `IntelliSenseTag_InsertedInBody_ParsedByIncludeReferenceParser`; `IncludeAttributeCoercionTests`
  (incl. `Expand_TagAttributes_BindTyped_AndLeaveUnmatchedRaw`); live Monaco interaction is
  browser-tested.)*
- **IDEA-US-F9 ✅** As an Author, saving a page tells me about unresolved tags, undeclared attributes,
  badly typed values and anything the sanitizer would strip; a library citizen with unsafe JS/CSS or
  malformed settings cannot be packed; CI checks every shipped package and seed page. *(verified by
  `PageMarkupValidatorTests`, `CitizenValidatorTests`,
  `ShippedContentValidationTests.EveryShippedPackage_PassesCitizenValidation`,
  `ShippedContentValidationTests.EverySeedPage_ValidatesAgainstTheShippedPackages`.)*
- **IDEA-US-F11 ✅** As a Citizen-Dev, a package that hard-codes its own asset URLs (Cyberspace's
  circuitboard textures) uses the mount the host serves it under, `/_ideas/{Category}/{key}/{version}`,
  and every file it names is in its assets; a stale category such as the retired `Widget` fails CI.
  *(verified by `ShippedContentValidationTests.EveryShippedPackage_SelfReferencingAssetUrls_MatchItsMountAndExist`,
  `EveryLibrarySource_SelfReferencingAssetUrls_MatchItsMountAndExist`,
  `SelfReferencingAssetUrlCheck_FlagsAWrongCategory`.)*
- **IDEA-US-F10 ✅** As a user who forgot my password, I follow "Forgot password?" on `/login`, get an
  emailed link to this site's `/account/reset` page (absolute, from `MindAttic:Auth:Reset:PublicBaseUrl`:
  `https://localhost:7207` in Development; the company site and the demo each set their own in
  `infra/main.bicep`), and setting a new password there replaces the old one. Mail is sent only when the
  Vault `Notifications` SMTP settings are configured. *(verified by
  `PasswordResetFlowTests.RequestReset_EmailsAnAbsoluteLinkToTheResetPage_WhichResetsThePassword`,
  `PasswordResetFlowTests.TheResetAndForgotPages_AreAnonymous`,
  `PasswordResetFlowTests.EachAzureSite_SetsItsOwnPublicBaseUrl`.)*

## Epic G — Page authoring enhancements

- **IDEA-US-G1 ✅** As an Author, I set a page's Theme from a dropdown in the collapsible Page Properties
  panel, so theme assignment is metadata, not markup. *(verified by
  `AdminAssignmentTests.CatalogFilter_Theme_ReturnsOnlyThemes`,
  `AdminAssignmentTests.ThemeToken_PinnedVersion_ParsesBack`; the panel UI is browser-confirmed.)*
- **IDEA-US-G2 ✅** As an Author, I can set a custom SEO Title and Description for a page.
  *(verified by `PageAdminServiceTests`: `Save_WithSeoFields_PersistsThroughGetAsync`,
  `Save_WithNullSeoFields_ReturnsNullOnLoad`.)*
- **IDEA-US-G3 ✅** As a Citizen-Dev, the first-party library lives in the same git repo as the engine
  (`library/`) without coupling the two build graphs. *(Abstractions types used by library citizens are
  exercised by `PackerTests` and `ManifestAssetPackerTests`; `ma-idea verify` is green across all 53
  `.idea`s.)*
- **IDEA-US-G4 ✅** As an Author, I configure each citizen instance on a page — a component's tag
  attributes, or the theme/plugin/code-page slots — from a generated editor, and share configuration by
  Copy/Paste between instances of the same citizen. *(verified by `InstanceSettingsTests`,
  `BodyTagIndexTests`, `InstanceClipboardTests`,
  `IdeaListTests.RoundTrip_CarriesThemeAndPluginInstanceSettings`.)* See [BIBLE §4.5](BIBLE.md#M.IDEA-§4.5).
- **IDEA-US-G5 ✅** As an Author, I can move a page through a named workflow whose transitions are
  role-gated, and only the `Published` state publishes it. *(verified by `WorkflowServiceTests`.)*
- **IDEA-US-G6 ✅** As a Visitor, an old or vanity slug answers 301 to the page's current slug.
  *(verified by `SlugRedirectServiceTests`.)*
- **IDEA-US-G7 ✅** As an Author, tagless instance settings keep a version history and roll back.
  *(verified by `WidgetInstanceSettingsServiceTests`.)*

## Epic H — Plugin/Component taxonomy

- **IDEA-US-H1 ✅** As an Operator, I pick the Plugins active on a page from a checkbox list in Page
  Properties, or let the page inherit the site's `plugins.default`; an explicitly empty selection means
  none. *(verified by `EffectivePluginsTests`: `NoSelection_InheritsTheSiteDefaults`,
  `ExplicitEmptySelection_MeansNoPlugins`, `OwnSelection_Wins`;
  `ContentLifecycleServiceTests.ActivePluginsJson_VersionedPin_BlocksDeletion`.)*
- **IDEA-US-H2 ✅** As an Author, I can place `<Plugin.Tooltip />` inline in a page body to activate a
  Plugin on that page without going through the Admin selection. *(verified by
  `RenderGuardTests.Parse_DottedTag_CollectedWithCorrectKind`,
  `PageAssetsTests.CompiledPlugin_AllAssetsOf_HarvestsViaActivator`.)*
- **IDEA-US-H3 ⬜** As an Author, I can place `<Theme.Cyberspace />` inline in a page body to override the
  page's Theme for that render without changing the Page Properties selection. *(not implemented:
  `PageHost` takes the theme from the page or site only.)*
- **IDEA-US-H4 ✅** As a Citizen-Dev, Components nest: a paired tag passes its inner tags to the outer
  component as `ChildContent`. *(verified by
  `RenderGuardTests.Expander_NestedPascalTags_OuterReceivesInnerAsChildContent`.)*
- **IDEA-US-H5 ✅** As a Citizen-Dev, the library's 53 `.idea`s are Themes (7), Plugins (15) and
  Components (31), each packing clean, and a retired category is a hard validation error. *(verified by
  `ShippedContentValidationTests.EveryShippedPackage_PassesCitizenValidation`,
  `ManifestValidatorTests.RetiredCategory_IsHardError`.)*
- **IDEA-US-H6 ✅** As a Citizen-Dev, a Plugin declares whether it renders before or after the body, and
  author order is kept within each slot. *(verified by `PluginSlotTests`.)*
- **IDEA-US-H7 ✅** As a Citizen-Dev, a component can list another page's children (scoped to the site)
  and read their metadata in one query. *(verified by `PageTreeFeatureTests`:
  `ChildrenOf_PopulatesPageId_SoMetadataCanBeJoined`, `ChildrenOfSlug_ScopedToSite_ReturnsOnlyThatSitesChildren`,
  `ChildrenOfSlug_UnknownSite_FallsBackToTheUnscopedLookup`,
  `IPageTree_DefaultOverload_DelegatesToTheSlugOnlyForm`; `ComponentMetadataServiceTests`.)*

## Epic I — Media storage

> The store/endpoint fixtures — `LocalDiskMediaStoreTests`, `MediaEndpointTests`,
> `ThresholdSpillStreamTests` and `AzureBlobMediaStoreIntegrationTests` — live in the sibling
> **MindAttic.Media** repo (`src/MindAttic.Media.Tests`), where the code under test lives; the codex
> doctor scans only this repo's test tree and reports them as warnings.

- **IDEA-US-I1 ✅** As an Operator, I can point the CMS at Azure Blob Storage by setting
  `Media:Provider=azure` (plus `Media:Azure:ConnectionString` **or** `BlobServiceUri`), and every page
  keeps working untouched, because `/_media/{uid}` is the contract. An unknown provider or Azure without
  credentials fails at startup. *(verified by `MediaProviderSetupTests.NoConfiguration_KeepsTheLocalDiskStore`,
  `ProviderAzure_ReplacesTheStoreAndRegistersASigner`,
  `ProviderAzure_CarriesSignedUrlLifetimeThroughToTheEndpointOptions`,
  `ProviderAzure_WithoutCredentials_FailsClosed`, `UnknownProvider_FailsClosed`.)*
- **IDEA-US-I2 ✅** As a Visitor, I can scrub through a video on a page, because `/_media/{uid}` 302s to a
  short-lived SAS URL and Azure serves the Range requests directly. *(verified by
  `MediaEndpointTests.RedirectsToASignedUrlWhenASignerIsRegistered`,
  `FallsBackToStreamingWhenTheSignerDeclines`;
  `AzureBlobMediaStoreIntegrationTests.SignedUrlServesTheBytesAndHonoursRangeRequests`, `SignedUrlExpires`,
  `PublicReadModeHandsOutThePlainUrlRebasedOnTheCdnOrigin`.)*
- **IDEA-US-I3 ✅** As an Operator, I can upload a file far larger than memory without the app buffering
  it. *(verified by `LocalDiskMediaStoreTests.Upload_OverThreshold_SpillsToDiskWithIntactBytesAndHash`,
  `Upload_AtExactlyThreshold_StaysInline`, `ThresholdSpillStreamTests.SpillsOnceAndPreservesEveryByteInOrder`,
  `CopyAndHashMatchesAOneShotHashOverTheSameBytes`,
  `AzureBlobMediaStoreIntegrationTests.LargePayloadStreamsUpAndBackWithItsHashIntact`.)*
- **IDEA-US-I4 ✅** As a Visitor, a repeat request for an unchanged asset costs no bytes, and a non-inline
  asset downloads under its real filename. *(verified by
  `MediaEndpointTests.ServesInlinePayloadWithEtagAndRangeSupport`,
  `RepeatRequestWithMatchingEtagIsNotModified`, `ServesAByteRangeOutOfALargeSpilledPayload`,
  `NonInlineTypeIsServedAsAnAttachment`, `UnknownUidIs404`, `DeletedItemIs404`.)*
- **IDEA-US-I5 ✅** As an Operator, I can get a video into the CMS from the command line with
  `--upload-media <file…> [--folder site] [--media-type video] [--dry-run]`. *(verified by
  `UploadMediaCliTests.UploadsAVideoWithTheRightContentTypeAndMediaType`, `UploadsEveryFileUpToTheNextFlag`,
  `DryRunUploadsNothing`, `MissingFileFailsBeforeUploadingAnything`, `NoFilesIsAnError`,
  `UnknownExtensionFallsBackToOctetStream`.)*
- **IDEA-US-I6 ⬜** As an Author, I can hand the CMS **pixels instead of a file path** — paste a base64
  image (or a clipboard capture) and have it become a stored asset with a `/_media/{uid}` URL, so base64
  never reaches a page. Lands in MindAttic.Media, surfaced through the host CLI and the Admin Media panel.
  Lowest priority.
- **IDEA-US-I7 ✅** As an Operator, `--extract-media` lifts inline base64 images out of page bodies and
  stylesheets into managed assets, deduplicated by content, leaving undecodable data inline and reported.
  *(verified by `ExtractMediaCliTests`.)*

## Epic J — Azure deployment

- **IDEA-US-J1 ✅** As a Maintainer, CI can restore and publish this repo without my dev box, because every
  private MindAttic package is vendored into `lib/local-packages/` and `nuget.config` lists it first.
  *(verified by `DeploymentPackagingTests.EveryReferencedMindAtticPackageIsVendoredForCi`,
  `NugetConfigListsTheVendoredFeed`, `VendoredPackagesAreTrackedRatherThanGitIgnored`.)*
- **IDEA-US-J2 ✅** As an Operator, App Service can tell whether the site is alive, because `/_health`
  answers 200 without touching the database, as soon as the server listens, and reports whether the boot
  sequence has finished and which build is running. *(verified by
  `DeploymentPackagingTests.ProductionRequiresItsDataProtectionSettingsByName`,
  `DeployWorkflowPointsAtProjectsThatExist`, `StartupGateTests.HealthReportsReadinessAndBuild`,
  `StartupGateTests.BeforeReadinessOnlyHealthIsServed`.)*
- **IDEA-US-J3 ✅** As a Maintainer, the engine ships with no known-vulnerable dependency, and the security
  floors cannot be silently reverted. *(verified by
  `DeploymentPackagingTests.SecurityPinnedPackagesAreNotDowngraded`.)*
- **IDEA-US-J4 ✅** As an Operator, I can stand the whole estate up with one command
  (`./infra/provision.ps1 -ResourceGroup rg-mindattic-ideas`), passwordless throughout. The company site
  and the demo run on it. *(verified by `DeploymentPackagingTests`, which guards the packaging and
  configuration contract the estate depends on; live at https://mindattic.azurewebsites.net.)*
- **IDEA-US-J5 ✅** As a Maintainer, a push to `master` builds, tests, migrates and deploys both sites over
  GitHub OIDC, with deploy gated on green tests and on the migration having applied; the company site is
  proven ready on the pushed commit before the demo is touched, and a transient failure during boot is
  retried instead of crashing the container. *(verified by
  `DeploymentPackagingTests.DeployWorkflowPointsAtProjectsThatExist`,
  `DeployProvesTheCompanySiteReadyOnThisCommitBeforeTouchingTheDemo`,
  `TheServerListensBeforeTheBootSequenceAndTheBootSequenceIsRetried`, `StartupGateTests`; live:
  `azure-deploy.yml` run 37156225976 on 2026-10-03, every job green, the company site ready on its commit
  four minutes after the restart.)*
- **IDEA-US-J6 ✅** As a visitor evaluating Ideas, I can sign in to a public demo whose login is revealed
  behind Turnstile and which is wiped and re-provisioned every hour. *(verified by `DemoRevealTests`,
  `AdminBootstrapTests`, `SeedServiceTests.WithAnIdealist_SeedsOnlyTheStructuralMinimum`,
  `DeploymentPackagingTests.DemoResetStopsTheDemoAndPinsTheNewPasswordBeforeReplacingItsDatabase`; the
  `demo-reset.yml` run of 2026-10-03 signed in with the new password and published it.)*

## Epic K — Content portability

- **IDEA-US-K1 ✅** As a Maintainer, I can move an authored site between environments, because
  `--export-idealist` writes pages, settings, per-component metadata and media into one `.idealist` and
  `--import-idealist` applies it. *(verified by `IdeaListTests.RoundTrip_PreservesTheAuthoredPage`,
  `SlugFilter_ExportsOnlyTheMatchingSubtree`, `PageTree_SurvivesOnParentUid`, `DryRunImport_WritesNothing`.)*
- **IDEA-US-K2 ✅** As an Operator, importing into an independently seeded database **adopts** its pages
  instead of colliding with them, and importing into another site copies rather than moves.
  *(verified by `IdeaListTests.ImportAdoptsAnIndependentlySeededPage_BySlug_RatherThanDuplicatingIt`,
  `SecondImportUploadsNothingAndCreatesNothing`,
  `IntoSite_CopiesThePagesRatherThanMovingThemOffTheSiteThatHasThem`.)*
- **IDEA-US-K3 ✅** As an Author, every media reference still resolves after the move, because import
  rewrites media uids through an old→new map. *(verified by
  `IdeaListTests.MediaUidsAreRemapped_SoEveryReferenceStillResolves`.)*
- **IDEA-US-K4 ✅** As an Operator, an idealist cannot silently grant itself raw-markup trust: the import
  states how many pages carry `Author` trust and `--untrusted` downgrades them. *(verified by
  `IdeaListTests.UntrustedFlag_DowngradesAuthorTrust`,
  `AnIdeaListFromAFutureFormat_IsRefusedRatherThanPartiallyApplied`, `NotAnIdeaList_IsReportedRatherThanThrowing`.)*
- **IDEA-US-K5 ✅** As an Operator, an idealist's Packages install in order before any content, and an
  unmet page `Uses[]` fails the whole apply with nothing written. *(verified by
  `IdeaListTests.Packages_InstallInListedOrder_LaterEntryCanRequireAnEarlierOne`,
  `PackagesFailure_AbortsBeforeAnyPageIsWritten`, `PageUsesUnmet_FailsLoudly_NoPartialApply`,
  `PackageResolver_SearchesMultipleDirectoriesInOrder_FirstMatchWins`,
  `ComposeIdealist_PackagesOnly_ProducesAnEmptySiteContentFreeArtifact`.)*
- **IDEA-US-K6 ✅** As an Operator, a deployment with no idealist configured installs the whole library,
  and one with an idealist applies it and refuses to start if it fails. *(verified by
  `BootProvisioningTests`.)*

## Epic L — Multi-domain

- **IDEA-US-L1 ✅** As an Operator, one Ideas deployment can serve several domains, because
  `ISiteResolver` matches the request host against each site's `HostBindings`. *(verified by
  `SiteResolutionTests` — hostname/port/wildcard/catch-all matching, precedence, IPv6 literals, stable
  tie-breaking.)*
- **IDEA-US-L2 ✅** As an Operator, an existing single-site deployment is unaffected, because a site with no
  bindings still answers every hostname it is the default for. *(verified by
  `SiteResolutionTests.TheExistingSingleSiteInstallIsUnaffected`, `AnUnboundHostFallsBackToTheDefaultSite`.)*
- **IDEA-US-L3 ✅** As a Visitor, the right site keeps answering **after** the page goes interactive,
  because the host is read from `NavigationManager.BaseUri`. *(verified by
  `SiteResolutionTests.PageHostReadsTheRequestHostFromNavigationManager_NotHttpContext`.)*
- **IDEA-US-L4 ✅** As an Admin, I can add and bind a domain without touching SQL in **Admin → Sites**.
  *(verified by `SiteResolutionTests.CreatingASite_NormalizesItsBindings_AndDoesNotStealDefault`,
  `TwoSitesCannotClaimTheSameHostname`, `TheDefaultSiteCannotBeDeleted_AndNeitherCanOneThatStillHasPages`,
  `MakeDefault_LeavesExactlyOneDefault`, `TheResolverAndTheAdminProbeAgree`.)*
- **IDEA-US-L5 ✅** As a Maintainer, an idealist carries exactly one site and import creates that site by
  key rather than dumping onto the default. *(verified by
  `IdeaListTests.ExportCarriesOneSite_AndImportCreatesThatSiteRatherThanDumpingOntoTheDefault`,
  `ExportTakesOnlyTheNamedSitesPages`, `ExportWithAnUnknownSiteKey_FailsRatherThanExportingTheWrongSite`.)*

## Epic M — Marketing pages

- **IDEA-US-M9 ⬜** As a reader, `/ideas` is a Data page composed of discrete components rather than one
  compiled `Component.IdeasBrochure`, so the brochure can be edited without a redeploy.

## Epic N — Themes

- **IDEA-US-N1 🟡** As a Visitor, every theme has an AA-compliant light and dark palette; the site's default
  mode applies on first visit, my toggle choice persists, and neither flashes the wrong mode. *(no
  automated test: contrast was checked by hand with a WCAG relative-luminance script against every theme ×
  mode × text/muted/link/button pair.)*

## Priority backlog

1. **IDEA-US-N1** — an automated contrast test over every theme × mode.
2. **IDEA-US-M9** — recompose `/ideas` from components.
3. **IDEA-US-H3** — inline `<Theme.X />` override.
4. **IDEA-US-I6** — paste-to-asset media input.

## Tickets
> Permanent log of every change and fix — this repo's ticket system. Rows are append-only: never
> delete or reword one; only move its Status (open → closed / wont-do) and fill in Ref. Status is
> a word, not a glyph, so tickets don't count toward the story index. Keep this section last.

| ID | Date | Type | Status | Summary | Ref |
|---|---|---|---|---|---|
| IDEA-T1 | 2026-10-12 | docs | closed | Start the permanent ticket log in USER_STORIES.md | — |
| IDEA-T2 | 2026-10-13 | chore | closed | Move tools\deploy.ps1 to root deploy.ps1: rebuild only on change, -Force/-Launch, generate C:\Apps\Ideas\deploy.bat (replaces launch.bat); run.bat kept | deploy.ps1 |
| IDEA-T3 | 2026-10-14 | chore | wont-do | NUnit tests for InstanceConfigService (src/MindAttic.Ideas.Core/Services/InstanceConfigService.cs, zero coverage): GetInstancesAsync tree order page/theme/theme-Uses plugins/page plugins/body tags with correct Depth and InstanceSource, page ThemeKey overriding site DefaultThemeKey, plugin dedupe between theme [Uses] and page selection, fallback to the site plugins.default setting when ActivePluginsJson is empty (SiteDefaultPlugin), body tags only scanned for Data pages, untagged tags resolving Component then Plugin, unresolved citizens shown as (not installed) with Resolved=false; SaveSettingsAsync returning the stale-instance and not-installed errors, slot saves writing widgetRef Kind.key@version, and tag saves dropping unknown/invalid values while preserving an unchanged hand-written attribute that does not type-check - this is the admin settings editor that rewrites author BodyHtml | portfolio reset: audit-generated test backfill, out of milestone |
| IDEA-T4 | 2026-10-14 | chore | wont-do | NUnit tests for CompiledContentSource (src/MindAttic.Ideas.Core/Discovery/CompiledContentSource.cs): convention discovery from namespace MindAttic.Ideas.{Kind}.{Key} plus Vn class name (V1, V11, lowercase v), dotted key paths lowercased, Kind chosen by base class Page/Theme/Plugin/Component, [Idea] attribute overriding key/version/displayName/category/scope/renderMode, abstract and non-conforming subclasses (e.g. FreeFormPage, MissingPageHost) skipped, ReflectionTypeLoadException tolerated, AssetMount _content/{AssemblyName}, Origin Compiled and Priority 100 - this decides which compiled citizens the catalog registers | portfolio reset: audit-generated test backfill, out of milestone |
| IDEA-T5 | 2026-10-14 | chore | wont-do | NUnit tests for SeedReposCli (src/MindAttic.Ideas.Blazor/Cli/SeedReposCli.cs, 520 lines, untested): SlugFor folding dots/underscores/spaces and collapsing dashes (MindAttic.Vault to mindattic-vault), TitleFor keeping dots on lowercase domain names, FindExistingPage precedence repo-metadata identity then canonical slug then LegacySlugAliases, IsStockPluginSelection only upgrading verbatim seeder plugin sets and treating bad JSON as hand-edited, StubReadme content when README missing, rename recording PageSlugHistory and refreshing Title/SeoTitle, author theme/plugin choices never clobbered, vanished repos soft-disabled, empty repo list refusing to run; refactor HttpClient injection if needed to drive RunAsync against an in-memory DB | portfolio reset: audit-generated test backfill, out of milestone |
| IDEA-T6 | 2026-10-14 | chore | wont-do | NUnit tests for the ma-idea SDK CLI verbs (src/MindAttic.Ideas.Sdk/Program.cs, no test coverage): verify parsing uses entries Kind.key[@n], reporting MISSING/unparseable and exiting 1 vs OK 0; upgrade exit code 1 for RejectDowngrade/Blocked/HashConflict against sibling .idea files; nupkg producing MindAttic.Ideas.{Category}.{Key} at {n}.0.0 with content/{key}.idea; inspect/list output and unreadable-manifest handling; pack/sign/nupkg missing-argument and missing-file exit 2; unknown verb exit 2; disable always 2 - extract verb logic into a testable class or run the built exe from tests | portfolio reset: audit-generated test backfill, out of milestone |
| IDEA-T7 | 2026-10-14 | chore | closed | IdeaBase.IsUnsafeUrl (src/MindAttic.Ideas.Abstractions/Bases.cs) only checks a TrimStart'd prefix, so 'java\tscript:', 'java\nscript:' and other control-char-obfuscated schemes pass, while browsers strip tab/CR/LF and run them: strip ASCII tab/CR/LF and control chars before the javascript:/data:/vbscript: check (body change only; Abstractions surface stays frozen) and add NUnit tests for SafeUrl covering case, leading whitespace, obfuscated forms, relative/http(s)/mailto/tel/null | e35895526208a854bf6aedc54be1bb9626c392d3 |
| IDEA-T8 | 2026-10-14 | chore | wont-do | NUnit tests for Demo credentials and Turnstile (src/MindAttic.Ideas.Blazor/Demo/DemoAccess.cs): KeyVaultDemoCredentialsSource 30s cache, a Key Vault failure cached as null and never thrown, OperationCanceledException propagated, single fetch under concurrent callers; CloudflareTurnstileVerifier true only for success plus matching action, remoteip sent only when present, fail-closed false on HTTP error/bad JSON; DemoOptions Enabled/RevealEnabled flags and DemoCredentials.Ready - DemoRevealTests only covers DemoReveal.HandleAsync with fakes | portfolio reset: demo deployment and Key Vault gone with Azure |
| IDEA-T9 | 2026-10-14 | chore | wont-do | NUnit/bUnit tests for library citizen CSS value guards (library/Components and library/Plugins V1.cs: TabBoard, Tabs, WebSnapshot Css(), Accordion/Callout/Carousel/CodeBlock Vars(), Gallery Clean(), BackHomeM/BackToTop/Footer/PinFooter/Tooltip/AtticFont/OutfitFont Css()): values containing < > { } ; are refused so settings cannot break out of the inline style block, no style/script emitted when nothing is set, TabBoard TabBoardConfig script only for non-default behaviors and alwaysShowTabPage string/bool binding, BackHomeM numbers in invariant culture - no library project has any tests today | portfolio reset: audit-generated test backfill, out of milestone |
| IDEA-T10 | 2026-10-14 | chore | wont-do | NUnit tests for LegionPersonas and Frontpage data logic (library/Components/LegionPersonas/PersonaModel.cs, library/Components/Frontpage/HubModels.cs): PersonaFiltering.Apply text search across name/archetype/worldview/background/quirk/bio case-insensitively, AND-ing facets, Enneagram filter, MinAge/MaxAge keeping null ages and ignoring defaults 0/120; PersonaData loading the embedded personas.json with distinct ordinal-sorted facets and ScoredCount; HubContent loading hub.json, attaching ecosystem.svg only to diagram sections, and throwing on a missing resource | portfolio reset: audit-generated test backfill, out of milestone |
| IDEA-T11 | 2026-10-14 | chore | wont-do | NUnit tests for IdeaListResolverFactory and CompositeIdeaListPackageResolver (src/MindAttic.Ideas.Blazor/IdeaListResolverFactory.cs, src/MindAttic.Ideas.Core/Portability/CompositeIdeaListPackageResolver.cs): factory returns the filesystem resolver alone when Ideas:NuGetFeedUrl is unset, defaults packages dir to {contentRoot}/library, composes filesystem-then-NuGet when a feed is configured; composite tries resolvers in order, first non-null stream wins, later resolvers not called, null when all miss - every .idealist entry point resolves packages through this | portfolio reset: audit-generated test backfill, out of milestone |
| IDEA-T12 | 2026-10-14 | chore | wont-do | NUnit tests for ExpandCssShorthandCli and SeedFromHtmlCli (src/MindAttic.Ideas.Blazor/Cli): expand-css-shorthand exits 1 for a missing --path, --dry-run never writes, unchanged files untouched, a file that fails CssConflictMerger.Normalize counted as failed with exit 1 and left as-is; seed from-html exits 1 with no site, dry run creates nothing, and re-runs upsert the hyperspace page and fromhtml ComponentMetadata without duplicating (make the hard-coded D: HTML path injectable to test) | portfolio reset: audit-generated test backfill, out of milestone |
| IDEA-T13 | 2026-10-14 | chore | wont-do | NUnit tests for SiteAdminService gaps (src/MindAttic.Ideas.Core/Services/SiteAdminService.cs): UpdateAsync not-found error, binding-conflict check excluding the site itself, name falling back to key, theme version <=0 becoming 1, theme mode normalized to light unless dark, bindings cleaned and de-duplicated; ListAsync ordering default first then Id with correct per-site PageCount; WhichSiteAsync null when no sites - SiteResolutionTests only covers Create/Delete/MakeDefault | portfolio reset: audit-generated test backfill, out of milestone |
| IDEA-T14 | 2026-10-14 | chore | wont-do | The SQL Server log migration in Ideas.Blazor Program.cs:131 only runs in Development; make sure production carries its logs into MindAttic.Log too | portfolio reset: production was Azure App Service, decommissioned 2026-11-26 |
| IDEA-T15 | 2026-10-15 | chore | closed | Remove duplicate command copies (/quickload, /quicksave) now centralized at the user level (~/.claude/commands) | M.FLOW-T14 |
| IDEA-T16 | 2026-10-16 | chore | closed | install.ps1 adds this repo's 8 .prose/commands stubs for the shared global commands, so any LLM client finds them | mindattic-agent-standard/install.ps1 run 2026-10-16 |
| IDEA-T17 | 2026-10-16 | chore | closed | Bug hunt: run an exhaustive /bughunt over the whole repo and fix every real bug found (each fix under its own fix ticket), then hunt again; close this only when a full pass finds nothing | 1268c0226faa8b4e96fcca830c4441b1c639b491 |
| IDEA-T18 | 2026-10-16 | chore | wont-do | Run the full unit test suite and fix every failure (each under its own fix ticket) until it passes; put the passing run in --ref. No test project: close this wont-do saying so | portfolio reset: open-ended run-until-green loop |
| IDEA-T19 | 2026-10-16 | chore | wont-do | Clean up code and docs: remove dead code, stale comments and outdated or duplicated docs, and simplify where behaviour doesn't change (/simplify); tests stay green | portfolio reset: open-ended cleanup sweep |
| IDEA-T20 | 2026-10-16 | docs | closed | docs/overview.md (the former README, now a generated wiki pointer per IDEA-T108) describes the local app, setup, usage, commands and current state as they are now | a236a661fd14011149c38b0e380d570c18cdf740 |
| IDEA-T21 | 2026-10-16 | docs | closed | Update USER_STORIES.md | — |
| IDEA-T22 | 2026-10-19 | chore | wont-do | Convert tracked source files to LF line endings via .gitattributes, per HOUSE-LAW-13 (low priority) | — |
| IDEA-T23 | 2026-10-20 | docs | closed | Publish MindAttic.Ideas docs to GitHub Pages via the shared Agency DocFX pipeline: run adopt-docs-site.ps1 (README.md as home page, docs/*.md as articles, API reference only where the code builds in CI), enable Pages with build_type=workflow, set the repo homepage URL, retire tools/build-readme.ps1 and README.htm, confirm the docs Actions run is green and https://mindattic.github.io/MindAttic.Ideas/ returns 200. Depends on MAT-T8. | — |
| IDEA-T24 | 2026-10-22 | docs | closed | Update USER_STORIES.md | — |
| IDEA-T25 | 2026-10-24 | fix | closed | DeploymentPackagingTests.EveryReferencedMindAtticPackageIsVendoredForCi fails on origin/main: MindAttic.Vault 6.0.0 (Blazor and Core csproj) and MindAttic.Log 3.0.0 (Core csproj) are referenced but lib/local-packages only vendors Vault 3.0.0 and Log 2.0.0, so the CI restore behind the 'ideas' MindAttic.Deploy app (azure-deploy.yml) will fail. Vendor the current .nupkgs and drop the stale ones (found by MAT-T26 sweep) | already done: MindAttic.Vault 7.0.0 and MindAttic.Log 3.0.0 vendored in lib/local-packages (5e1c0ea, 48ef31d) |
| IDEA-T26 | 2026-10-24 | docs | closed | Update USER_STORIES.md | — |
| IDEA-T27 | 2026-10-27 | fix | closed | Fails on main: MindAttic.Ideas.Tests.DeploymentPackagingTests.EveryReferencedMindAtticPackageIsVendoredForCi — These packages are referenced but not vendored, so a CI restore will fail. Copy the .nupkg into lib/local-packages/: MindAttic.Vault 6.0.0 (referenced by MindAttic.Ideas.Blazor.csproj) MindAttic.Log 3.0.0 (referenced by MindAttic.Ideas.Core.csproj) MindAttic.Vault 6.0.0 (referenced by MindAttic.I... (landed on main since the last green run: tickets MAT-T68, MAT-T67 in a51e017 Rename every deploy.ps1 -> run.ps1 and deploy.bat -> run.bat (MAT-T68); 71f6e5a Every launcher opens a menu first: 1) Deploy & Run 2) Run (MAT-T67)) | passes on main@3ae015b |
| IDEA-T28 | 2026-10-27 | docs | closed | Update USER_STORIES.md | — |
| IDEA-T29 | 2026-10-31 | feature | closed | LAMP: move MindAttic.Ideas's app-level settings and keys to MindAttic.Vault.Desktop (manifest, LoadOrSeed, shared named keys, cog opens Vault) | 80fffad LampSettingsTests (suite 631/631) |
| IDEA-T30 | 2026-10-31 | fix | closed | Ideas doesn't build: MindAttic.Media 2.0.0 is compiled against EF Core 10.0.14 but Ideas pins 10.0.12 (CS1705); move Ideas' EF Core references to 10.0.14 | e285926 build |
| IDEA-T31 | 2026-10-31 | fix | closed | EveryReferencedMindAtticPackageIsVendoredForCi fails: lib/local-packages lacks MindAttic.Log 3.0.0 (Core references it), so CI restore can't find it; vendor it | 48ef31d EveryReferencedMindAtticPackageIsVendoredForCi |
| IDEA-T32 | 2026-10-31 | fix | closed | Fails on main: the build — D:\Projects\MindAttic.worktrees\MindAttic.Ideas\main-tests\src\MindAttic.Ideas.Rendering\MindAttic.Ideas.Rendering.csproj : error NU1301: The local source 'D:\Projects\MindAttic.worktrees\MindAttic.Ideas\local-feed' doesn't exist. [D:\Projects\MindAttic.worktrees\MindAttic.Ideas\main-tests\MindAt... (landed on main since the last green run: tickets M.IDEA-T29, M.IDEA-T30, M.IDEA-T31 in 4f29f37 LAMP: the admin Settings tab links to Ideas' app settings in MindAttic Vault (M.IDEA-T29); 80fffad LAMP: Ideas' app-level settings (packages, media storage, sign-in security) are edited in MindAttic Vault and projected onto the configuration keys Ideas reads, below App Service settings; today's values imported once; Vault 7 + Authentication 7 vendored (M.IDEA-T29); 07d03fb Ideas.Tests: Microsoft.Extensions.Configuration/Options to 10.0.14 to match bunit and EF (NU1605) (M.IDEA-T30); 48ef31d Vendor MindAttic.Log 3.0.0 for CI restore; Core already referenced it (M.IDEA-T31); e285926 Move Ideas' EF Core references to 10.0.14 to match MindAttic.Media 2.0.0 (CS1705 build break) (M.IDEA-T30)) | passes on main@3ae015b |
| IDEA-T33 | 2026-10-31 | fix | closed | run.ps1 never runs the published exe with --write-settings-manifest (LAMP step 7), so a redeploy leaves Vault.Desktop's Ideas manifest stale until the app is next started (found by M.VALT-T73) | 3ae015b LampSettingsTests.RunScript_WritesTheSettingsManifestFromTheDeployedExe |
| IDEA-T34 | 2026-10-31 | fix | closed | Vendored lib/local-packages MindAttic.Authentication 7.0.0 and MindAttic.Vault 7.0.0 are stale same-version builds (11:07/11:14, before M.AUTH-T25 and M.VALT-T74), so the deployed Release Ideas writes the computed auth.crypto.effectiveMaxConcurrentHashes into its Vault manifest and lacks the local-root reload fix (found by M.VALT-T73) | 5e1c0ea DeploymentPackagingTests.VendoredPackagesMatchTheLocalFeedsSameVersion |
| IDEA-T35 | 2026-10-31 | chore | closed | Commit the component .idea packages re-signed by run.ps1's deploy (library/dist and Blazor library copies) so the checkout matches what's deployed | 719cbc5 |
| IDEA-T36 | 2026-10-31 | fix | closed | Ideas' /login (MindAttic.Authentication's strict CSP) likely blocks App.razor's inline theme script and any CDN assets, as IdiotProof's did (IP-T350); serve them locally and move the script to a file | 7745c34 |
| IDEA-T37 | 2026-10-31 | chore | closed | Commit the component .idea packages run.ps1's local deploy re-signed again while redeploying for M.IDEA-T36 (library/dist and Blazor library copies), so the checkout matches what's deployed | 1ebed0b |
| IDEA-T38 | 2026-10-31 | fix | closed | /login looks half-styled: its heading renders in Times New Roman and only the card is styled, with or without the auth CSP (seen during M.IDEA-T36); the auth page doesn't pick up the site's fonts/styles | b3501ed |
| IDEA-T39 | 2026-10-31 | chore | closed | Vault tab named after the repo: 'MindAttic Ideas' -> 'MindAttic.Ideas' | M.VALT-T78 1d6046c de1ec26 |
| IDEA-T40 | 2026-10-31 | chore | closed | Commit the .idea packages run.ps1's local deploy re-signed for M.IDEA-T39 (library/dist and the Blazor library copies) | M.VALT-T78 ad9ab3d 7b09a5d |
| IDEA-T41 | 2026-10-31 | fix | closed | Fails on main: the build — D:\Projects\MindAttic.worktrees\MindAttic.Ideas\main-tests\src\MindAttic.Ideas.Rendering\MindAttic.Ideas.Rendering.csproj : error NU1301: The local source 'D:\Projects\MindAttic.worktrees\MindAttic.Ideas\local-feed' doesn't exist. [D:\Projects\MindAttic.worktrees\MindAttic.Ideas\main-tests\MindAt... (landed on main since the last green run: tickets M.IDEA-T40 in ad9ab3d Commit the component .idea packages run.ps1's local deploy re-signed (library/dist and the Blazor library copies), so the checkout matches what's deployed (M.IDEA-T40)) | passes on main@de1ec26 |
| IDEA-T42 | 2026-10-31 | fix | closed | Fails on main: MindAttic.Ideas.Tests.DeploymentPackagingTests.VendoredPackagesMatchTheLocalFeedsSameVersion — Vendored packages differ from C:\LocalNuGet; copy the current .nupkg into lib/local-packages/: MindAttic.Vault.7.0.0.nupkg Assert.That(stale, Is.Empty) Expected: <empty> But was: < "MindAttic.Vault.7.0.0.nupkg" > (landed on main since the last green run: tickets M.IDEA-T39, M.IDEA-T40 in de1ec26 Admin settings panel and LAMP test comment name the Vault tab 'MindAttic.Ideas' (was 'Ideas') (M.IDEA-T39); ad9ab3d Commit the component .idea packages run.ps1's local deploy re-signed (library/dist and the Blazor library copies), so the checkout matches what's deployed (M.IDEA-T40)) | 721e1c4 |
| IDEA-T43 | 2026-10-31 | docs | closed | Update USER_STORIES.md | — |
| IDEA-T44 | 2026-11-01 | chore | closed | Rename MindAttic.Ideas to IdeaCms repo-wide (repo, folder, namespace, files, docs) | — |
| IDEA-T45 | 2026-11-01 | fix | closed | Fails on main: IdeaCms.Tests.DeploymentPackagingTests.VendoredPackagesMatchTheLocalFeedsSameVersion — Vendored packages differ from C:\LocalNuGet; copy the current .nupkg into lib/local-packages/: MindAttic.Vault.7.0.0.nupkg Assert.That(stale, Is.Empty) Expected: <empty> But was: < "MindAttic.Vault.7.0.0.nupkg" > (landed on main since the last green run: tickets IDEA-T44 in da53904 Rename MindAttic.Ideas to IdeaCms: repo, folder, namespaces, projects, docs and GitHub, decoupled from the MindAttic ecosystem branding (IDEA-T44)) | main@da53904 |
| IDEA-T46 | 2026-11-01 | chore | closed | Admin section bug hunt and cleanup pass | — |
| IDEA-T47 | 2026-11-01 | feature | closed | Add first-visit onboarding tour popups across the admin section using a JS tour library | — |
| IDEA-T48 | 2026-11-01 | fix | closed | Monaco editor: Insert from component palette can race a just-typed keystroke and clobber it | — |
| IDEA-T49 | 2026-11-01 | fix | closed | Public /frontpage throws an IntersectionObserver rootMargin error on load: library/Components/IdeaCmsFrontpage/V1.razor passes rootMargin '0px 0px -3rem 0px', and rootMargin accepts only px or %; use px | 18584e1 |
| IDEA-T50 | 2026-11-02 | docs | closed | Adopt MindAttic.Agency docs-site pipeline, publish README to GitHub Pages (HOUSE-LAW-14) | — |
| IDEA-T51 | 2026-11-02 | fix | closed | Bughunt sweep, two passes: find and fix real bugs across tracked source (user request 2026-11-02) | — |
| IDEA-T52 | 2026-11-02 | fix | closed | Command pointer in .agent/commands said a literal $source instead of its legacy path (install.ps1 escaping bug fixed in MAT-T84); point it at the real source, or the global command when the project copy is gone | — |
| IDEA-T53 | 2026-11-02 | fix | closed | Fix the open items the 2026-11-02 bughunt left for decision (site soft delete, CSS merge cascade order, same-version package overwrite, others) | — |
| IDEA-T54 | 2026-11-10 | chore | closed | Crash recovery: commit the command-catalog sync (.agent/commands/*.md) and regenerated docs/USER_STORIES.md left uncommitted by the session crash | — |
| IDEA-T55 | 2026-11-10 | chore | closed | Adopt the shared docs-site pipeline: turn on GitHub Pages | — |
| IDEA-T56 | 2026-11-17 | docs | closed | Update USER_STORIES.md | — |
| IDEA-T57 | 2026-11-17 | chore | closed | Azure deploy is failing: diagnose and fix the last 3 failed azure-deploy runs and the 40 failed hourly demo-reset runs | — |
| IDEA-T58 | 2026-11-17 | fix | closed | Fails on main: the build — D:\Projects\MindAttic.worktrees\IdeaCms\main-tests\src\IdeaCms.Packaging\IdeaCms.Packaging.csproj : error NU1301: The local source 'D:\Projects\MindAttic.worktrees\IdeaCms\local-feed' doesn't exist. [D:\Projects\MindAttic.worktrees\IdeaCms\main-tests\IdeaCms.slnx]; D:\Projects\MindAttic.worktrees... (landed on main since the last green run: tickets IDEA-T57 in fdf5289 Deploy pins the startup command (dotnet IdeaCms.Blazor.dll): the renamed entry assembly left two runtimeconfig.json files in wwwroot and App Service served its placeholder page (IDEA-T57)) | passes on main@b5b7ff8 |
| IDEA-T59 | 2026-11-18 | chore | closed | Development defaults point at Azure SQL (sql-mindattic-f65744) instead of LocalDB, so no local SQL Server is needed to develop | — |
| IDEA-T60 | 2026-11-18 | docs | closed | Update USER_STORIES.md | — |
| IDEA-T61 | 2026-11-22 | chore | wont-do | NUnit tests for InstanceConfigService.GetInstancesAsync: tree order, Depth/InstanceSource, theme override, plugin dedupe, site default plugin fallback, body tag scan, unresolved citizens | portfolio reset: audit-generated test backfill, out of milestone |
| IDEA-T62 | 2026-11-22 | chore | wont-do | NUnit tests for InstanceConfigService.SaveSettingsAsync: stale/not-installed errors, slot widgetRef writes, tag saves dropping invalid values while keeping unchanged hand-written attributes | portfolio reset: audit-generated test backfill, out of milestone |
| IDEA-T63 | 2026-11-22 | chore | wont-do | NUnit tests for ma-idea verify parsing/exit codes and upgrade exit code 1 cases; extract verb logic into a testable class if needed | portfolio reset: audit-generated test backfill, out of milestone |
| IDEA-T64 | 2026-11-22 | chore | wont-do | NUnit tests for ma-idea nupkg output, inspect/list output and unreadable-manifest handling | portfolio reset: audit-generated test backfill, out of milestone |
| IDEA-T65 | 2026-11-22 | chore | wont-do | NUnit tests for pack/sign/nupkg missing-argument/file exit 2, unknown verb exit 2, disable always 2 | portfolio reset: audit-generated test backfill, out of milestone |
| IDEA-T66 | 2026-11-22 | chore | wont-do | NUnit tests for KeyVaultDemoCredentialsSource: 30s cache, failure cached as null, cancellation propagated, single fetch under concurrency | portfolio reset: demo deployment and Key Vault gone with Azure |
| IDEA-T67 | 2026-11-22 | chore | wont-do | NUnit tests for CloudflareTurnstileVerifier (success+action, remoteip, fail-closed), DemoOptions flags and DemoCredentials.Ready | portfolio reset: demo deployment gone with Azure |
| IDEA-T68 | 2026-11-22 | chore | wont-do | Create a library test project and test Css()/Vars()/Clean() value guards across the library Components and Plugins refusing < > { } ; | portfolio reset: audit-generated test backfill, out of milestone |
| IDEA-T69 | 2026-11-22 | chore | wont-do | bUnit tests for TabBoard config script/alwaysShowTabPage binding and BackHomeM invariant-culture numbers | portfolio reset: audit-generated test backfill, out of milestone |
| IDEA-T70 | 2026-11-22 | docs | closed | 2026-11-22 morning | — |
| IDEA-T71 | 2026-11-24 | fix | wont-do | Hunt the whole repo for real bugs with no time limit and fix every confirmed one | portfolio reset: open-ended bughunt sweep |
| IDEA-T72 | 2026-11-24 | chore | closed | Move IdeaCms from MindAttic.Media / MindAttic.Media.Azure 2.0.0 to MindAttic.Storage / MindAttic.Storage.Azure 1.0.0 (same API, new namespaces) and update its docs | children done |
| IDEA-T73 | 2026-11-24 | chore | closed | IdeaCms.Core and IdeaCms.Blazor reference MindAttic.Storage / MindAttic.Storage.Azure 1.0.0 (vendored in lib/local-packages), with namespaces and the EF model snapshot updated; builds | f84c0ac |
| IDEA-T74 | 2026-11-24 | docs | closed | IdeaCms docs name MindAttic.Storage: docs/BIBLE.md, docs/BIBLE.digest.md, docs/DEPLOYMENT.md (vendored packages list), library/docs/data/components.json notes, tools/shoot/README.md | a06eec2 |
| IDEA-T75 | 2026-11-25 | feature | wont-do | Move IdeaCms (Azure web apps mindattic and mindattic-ideas-demo) off Azure to the Hetzner server | portfolio reset: app is local-only; public hosting/Hetzner out of scope for this milestone |
| IDEA-T76 | 2026-11-25 | chore | wont-do | Move IdeaCmsDev, MindAtticIdeas, MindAtticIdeasDemo, MindAtticIdeasDemoTemplate to Hetzner SQL with the DB move script, verify, and repoint IdeaCms's connection strings (Vault + server env file) | portfolio reset: app is local-only; public hosting/Hetzner out of scope for this milestone |
| IDEA-T77 | 2026-11-25 | feature | wont-do | Add IdeaCms to the reusable deploy workflow and a systemd/Caddy entry, deploy on push to main, verify /health and the main pages; if IdeaCms only runs locally, record that and close | portfolio reset: app is local-only; public hosting/Hetzner out of scope for this milestone |
| IDEA-T78 | 2026-11-26 | fix | closed | NamedBool/NamedString use FirstOrDefault on the CustomAttributeNamedArgument struct and read MemberName on the default value (NRE) whenever the named arg is absent; ResolveSettings swallows it so packed .idea manifests silently list no settings. Iterate via NamedValue instead. | 57e2af6 |
| IDEA-T79 | 2026-11-26 | chore | closed | Local development reads the local SQL copy from its own Development config (owner 2026-11-25: all local development runs off local SQL Server, MAT-T255); the User-level override and deployed settings still win. | — |
| IDEA-T80 | 2026-11-26 | fix | closed | Fails on main: the build — D:\Projects\MindAttic.worktrees\IdeaCms\main-tests\src\IdeaCms.Tests\IdeaCms.Tests.csproj : error NU1301: The local source 'D:\Projects\MindAttic.worktrees\IdeaCms\local-feed' doesn't exist. [D:\Projects\MindAttic.worktrees\IdeaCms\main-tests\IdeaCms.slnx] (landed on main since the last green run: tickets IDEA-T79, IDEA-T78 in 8adcf64 Development config points the app at the local SQL copy, so local runs use local SQL Server without relying on the User-level override (IDEA-T79); 57e2af6 Packer: read optional named attribute args without touching a default struct, so entry-type settings are no longer silently dropped (IDEA-T78)) | a0cd8cd1a8868ef84ed535dad488d2382b47ec7e |
| IDEA-T81 | 2026-11-26 | fix | closed | PackageInstallService treats any DbUpdateException as a concurrent install and does not restore the prior blob | f999350 |
| IDEA-T82 | 2026-11-26 | fix | closed | Program.cs runs UseHttpsRedirection before UseForwardedHeaders, so behind a TLS-terminating proxy every request looks like http and redirect-loops | 8aba953 |
| IDEA-T83 | 2026-11-26 | fix | closed | PageHost reserves every slug starting with 'admin' (e.g. 'administration', 'adminer') as not found; reserve only 'admin' and 'admin/...' | c1a2034 |
| IDEA-T84 | 2026-11-26 | fix | closed | seed repos: a GitHub README fetch failure (rate limit/5xx) overwrote the stored README with a description stub | 041ce51 |
| IDEA-T85 | 2026-11-26 | fix | closed | seed from-html: a missing HTML file overwrote the stored page content with empty | 44fadde |
| IDEA-T86 | 2026-11-26 | fix | closed | seed-readmes: a missing README overwrote the stored markdown with empty | 300624f |
| IDEA-T87 | 2026-11-26 | fix | closed | TabBoard panels use z-index 1100 and paint over the fixed header (z 200) and open modals (z 1000); drop to 1 | 1268c02 |
| IDEA-T88 | 2026-11-26 | chore | closed | Remove Azure leftovers after the 2026-11-26 decommission (MAT-T297): infra/provision.ps1 and infra/migrate.ps1 (running provision would recreate billable resources) and the Production Azure Data Protection setup | 0dd94a2 |
| IDEA-T89 | 2026-11-26 | feature | closed | IdeaCms: adopt (or confirm) the shared run menu over deploy-lib.ps1, run Redeploy, and confirm its exe lands and starts at R:\MindAttic\Apps\IdeaCms\Debug and \Release; repoint anything in the repo still naming an old deploy path. Outcome: both builds exist under R: and launch | e6baab2 |
| IDEA-T90 | 2026-11-26 | chore | closed | Delete the old C:\Apps\Ideas deploy (confirm first it is IdeaCms output from before the rename) now that R:\MindAttic\Apps\IdeaCms runs from both Debug and Release. Outcome: the folder is gone | — |
| IDEA-T91 | 2026-11-26 | fix | wont-do | Fails on main: IdeaCms.Tests.LampSettingsTests.RunScript_WritesTheSettingsManifestFromTheDeployedExe — run.ps1 runs the deployed exe with --write-settings-manifest Assert.That(manifest, Is.GreaterThan(0)) Expected: greater than 0 But was: -1 (landed on main since the last green run: tickets MAT-T306 in a042c62 IdeaCms adopts the shared run menu: run.ps1 on Invoke-AppRun replaces the C:\Apps\Ideas publisher, deploying IdeaCms.Blazor to R:\MindAttic\Apps\IdeaCms with the library pack, media carry-over and settings manifest as build steps; run.bat from Write-RunBat; README follows (MAT-T306)) | superseded by IDEA-T92: bisected to a042c62 |
| IDEA-T92 | 2026-11-26 | fix | closed | Fails on main: IdeaCms.Tests.LampSettingsTests.RunScript_WritesTheSettingsManifestFromTheDeployedExe — run.ps1 runs the deployed exe with --write-settings-manifest Assert.That(manifest, Is.GreaterThan(0)) Expected: greater than 0 But was: -1 (bisected to a042c62 "IdeaCms adopts the shared run menu: run.ps1 on Invoke-AppRun replaces the C:\Apps\Ideas publisher, deploying IdeaCms.Blazor to R:\MindAttic\Apps\IdeaCms with..." on main, reopening MAT-T306's work: fix what that commit changed so this passes again; bisected from the last green 1268c02 in 0 steps) | 08e92ac |
| IDEA-T93 | 2026-11-27 | chore | closed | Portfolio reset (MAT-T324): release charter (docs/RELEASE.md, one milestone), bible, and triage of every open ticket into epic>feature>task for: IdeaCms | c4a23a1 |
| IDEA-T94 | 2026-11-27 | feature | open | IdeaCms runs entirely on the owner's machine: installed from the shared run menu, local SQL Server, no cloud code, and docs that describe it as it is | — |
| IDEA-T95 | 2026-11-27 | feature | open | Every public page renders as designed and refuses unsafe links | — |
| IDEA-T96 | 2026-11-27 | feature | wont-do | README and deployment docs describe the local-only app deployed by the run menu, not Azure | MAT-T462: bucket dissolved; its docs features IDEA-T102, IDEA-T103 now serve IDEA-T94 |
| IDEA-T97 | 2026-11-27 | feature | open | Debug and Release deployed by the run menu to R:\MindAttic\Apps\IdeaCms and launching; old C:\Apps\Ideas deploy removed | — |
| IDEA-T98 | 2026-11-27 | feature | closed | Every default connection (EF design-time factory, host fallback, tools scripts) points at local SQL Server, not Azure SQL | children done |
| IDEA-T99 | 2026-11-27 | feature | open | Azure provisioning scripts and the production Azure Data Protection / Key Vault setup are removed | — |
| IDEA-T100 | 2026-11-27 | feature | open | Visible rendering bugs on /login and the public frontpage are fixed | — |
| IDEA-T101 | 2026-11-27 | feature | closed | IdeaBase.SafeUrl/IsUnsafeUrl refuse obfuscated script schemes | children done |
| IDEA-T102 | 2026-11-27 | feature | closed | docs/overview.md describes the local-only app, prerequisites and run menu as they are now | children done |
| IDEA-T103 | 2026-11-27 | feature | closed | DEPLOYMENT.md, DEV_LOGIN.md and the BIBLE describe local deploy and local SQL, with Azure marked retired | children done |
| IDEA-T104 | 2026-11-27 | fix | closed | Azure SQL is gone (MAT-T297): CmsDbContextFactory's no-config fallback (sql-mindattic-f65744.database.windows.net/IdeaCmsDev, AD auth), the host's no-configuration fallback, tools/install-library.ps1 and tools/import-frontpage.ps1 (az access token) all point at Azure SQL; repoint them to the local SQL Server IdeaCms database used by Development config (8adcf64), drop the az login requirement, and build | 27bcc08 |
| IDEA-T105 | 2026-11-27 | docs | closed | Rewrite docs/DEPLOYMENT.md for the run menu deploy to R:\MindAttic\Apps\IdeaCms and local SQL (Azure App Service, CI azure-deploy, Key Vault, Blob and the public demo marked retired 2026-11-26); update DEV_LOGIN.md and the BIBLE's Azure hosting statements to match, then regenerate BIBLE.digest.md | bff1da4 |
| IDEA-T106 | 2026-11-27 | feature | wont-do | MS-9 check #2 (exists) fails: Release build deployed to R:\MindAttic\Apps\IdeaCms\Release | duplicate of IDEA-T89 (deploy to R:), which makes MS-9 check #2 pass |
| IDEA-T107 | 2026-11-29 | feature | closed | Replace the README-rendered GitHub Page with a marketing brochure (.github/brochure.json, shared Agency generator, MAT-T356) | cff6da9 |
| IDEA-T108 | 2026-11-29 | chore | closed | README.md becomes the standard short pointer to the repo's MindAttic docs wiki page; its full content moves to docs/overview.md, the wiki front page (MAT-T355) | — |
| IDEA-T109 | 2026-11-30 | feature | closed | Authors compose pages from citizen tags in free markup; every body is sanitized, assets cascade in order and the right page answers every route. | built: MAT-T384 spec |
| IDEA-T110 | 2026-11-30 | feature | closed | Tags resolve to citizens, trust is stamped at write time, bodies are sanitized, pages are managed and the front page is routed. | built: MAT-T384 spec |
| IDEA-T111 | 2026-11-30 | feature | closed | As an Author, I can place a `<Kind.Key />` tag (optionally `data-version=n`) in free-form markup and have it resolve to the right citizen, so I compose without zones. | built: IDEA-US-A1, verified by `RenderGuardTests.TryParseTag_ShortForm_WithVersionAndDottedKey`, `RenderGuardTests.Parse_DottedTag_CollectedWithCorrectKind`, `RenderGuardTests.Parse_PascalTag_WithUnr… |
| IDEA-T112 | 2026-11-30 | feature | closed | As a Visitor, a code-page `<CmsInclude>` and a data-page tag render identically for Resolved/Missing/Disabled outcomes, so the authoring path doesn't change behavior. | built: IDEA-US-A2, verified by `CmsIncludeParityTests.CmsInclude_MatchesDataPageInclude`. |
| IDEA-T113 | 2026-11-30 | feature | closed | As an Author with the `Cms.AuthorRawMarkup` claim, my page is stamped `Author` trust at write time (without it, `Untrusted`), and my deliberate JavaScript runs from the Page JS field. | built: IDEA-US-A3, verified by `PageAuthoringTests.Stamp_WithClaim_IsAuthor_AndCapturesUid`, `Stamp_WithoutClaim_IsUntrusted`, `Stamp_TruncatesUidTo64`. |
| IDEA-T114 | 2026-11-30 | feature | closed | As a Visitor, every page body is sanitized before it renders: no script, handler, executable URL, frame, form or style element survives at any trust level; Author pages keep their citizen tags and settings, Untrusted pages keep none. | built: IDEA-US-A4, verified by `RawContentGateTests`: `Author_ScriptStyleHandlersAndFrames_AreStripped`, `Author_KeepsCitizenTagsAndTheirSettings_ButNotHandlersOrScriptUrls`, `Author_KeepsSanitizedIn… |
| IDEA-T115 | 2026-11-30 | feature | closed | As an Author, I can CRUD pages with soft-delete and publish/enable under the Admin policy. | built: IDEA-US-A5, verified by `PageAdminServiceTests`, `AdminServiceContractTests`. |
| IDEA-T116 | 2026-11-30 | feature | closed | As a Visitor, the seeded Frontpage Data page renders its library components through its theme; the seed creates it, migrates a stock compiled copy to the Data page, and never overwrites an admin-authored one. | built: IDEA-US-A6, verified by `SeededPageRenderTests`: `SeedBodyTags_ParseToCorrectKind_FloatingVersion`, `FrontpageBody_AllSeedTokens_ParseFromTheRealSeededPage`, `Seed_MigratesStockCodeFrontpage_T… |
| IDEA-T117 | 2026-11-30 | feature | closed | As a Visitor, navigating to the application with no route forwards me to the site's front page: the Site-scope `page.frontpage` setting, else the Host-scope one (default `frontpage`); the stock home page is soft-disabled by the seed. | built: IDEA-US-A7, verified by `SeededPageRenderTests.Seed_SoftDisablesStockHomePage_AndNeverAnEditedOne`; the forward observed live — `GET /` → 302 → `/frontpage`. |
| IDEA-T118 | 2026-11-30 | feature | closed | Page Properties, SEO, instance settings, workflow, redirects and setting history. | built: MAT-T384 spec |
| IDEA-T119 | 2026-11-30 | feature | closed | As an Author, I set a page's Theme from a dropdown in the collapsible Page Properties panel, so theme assignment is metadata, not markup. | built: IDEA-US-G1, verified by `AdminAssignmentTests.CatalogFilter_Theme_ReturnsOnlyThemes`, `AdminAssignmentTests.ThemeToken_PinnedVersion_ParsesBack`; the panel UI is browser-confirmed. |
| IDEA-T120 | 2026-11-30 | feature | closed | As an Author, I can set a custom SEO Title and Description for a page. | built: IDEA-US-G2, verified by `PageAdminServiceTests`: `Save_WithSeoFields_PersistsThroughGetAsync`, `Save_WithNullSeoFields_ReturnsNullOnLoad`. |
| IDEA-T121 | 2026-11-30 | feature | closed | As a Citizen-Dev, the first-party library lives in the same git repo as the engine (`library/`) without coupling the two build graphs. | built: IDEA-US-G3, verified by Abstractions types used by library citizens are exercised by `PackerTests` and `ManifestAssetPackerTests`; `ma-idea verify` is green across all 53 `.idea`s. |
| IDEA-T122 | 2026-11-30 | feature | closed | As an Author, I configure each citizen instance on a page — a component's tag attributes, or the theme/plugin/code-page slots — from a generated editor, and share configuration by Copy/Paste between instances of the same citizen. | built: IDEA-US-G4, verified by `InstanceSettingsTests`, `BodyTagIndexTests`, `InstanceClipboardTests`, `IdeaListTests.RoundTrip_CarriesThemeAndPluginInstanceSettings`. |
| IDEA-T123 | 2026-11-30 | feature | closed | As an Author, I can move a page through a named workflow whose transitions are role-gated, and only the `Published` state publishes it. | built: IDEA-US-G5, verified by `WorkflowServiceTests`. |
| IDEA-T124 | 2026-11-30 | feature | closed | As a Visitor, an old or vanity slug answers 301 to the page's current slug. | built: IDEA-US-G6, verified by `SlugRedirectServiceTests`. |
| IDEA-T125 | 2026-11-30 | feature | closed | As an Author, tagless instance settings keep a version history and roll back. | built: IDEA-US-G7, verified by `WidgetInstanceSettingsServiceTests`. |
| IDEA-T126 | 2026-11-30 | feature | closed | Packages load in collectible contexts and their css/scripts hoist in cascade order. | built: MAT-T384 spec |
| IDEA-T127 | 2026-11-30 | feature | closed | As an Operator, a `.idea` citizen loads through a per-package collectible ALC; host types unify by reference identity and others delegate to the default resolver. | built: IDEA-US-E1, verified by `AlcAwareTypeResolverTests`, `CmsPackageLoadContextTests`. |
| IDEA-T128 | 2026-11-30 | feature | closed | As an Author, a page's citizen css/scripts are ordered, deduped, and hoisted into `<head>`, fed by the manifest→`Extra` data path. | built: IDEA-US-E2, verified by `PageAssetCollectorTests`, `AssetDataPathTests.Install_Then_Reload_SurfacesManifestCssScripts_OntoDescriptorExtra`, `UsesDeclarationTests.Collect_FromUses_HoistsReferen… |
| IDEA-T129 | 2026-11-30 | feature | closed | As a Citizen-Dev, a `[Uses]`/`uses[]` declaration parses (bare floats, pinned, case-insensitive kind, rejects malformed) and drives hoisting + the delete-guard. | built: IDEA-US-E3, verified by `UsesDeclarationTests.TryParseUse_BareKey_FloatsToLatest`, `UsesDeclarationTests.TryParseUse_RejectsMalformed`. |
| IDEA-T130 | 2026-11-30 | feature | closed | As an Operator, a corrupt manifest during reload doesn't abort the reload — it leaves that descriptor's `Extra` null. | built: IDEA-US-E4, verified by `AssetDataPathTests.CorruptManifestJson_DoesNotAbortReload_LeavesThatExtraNull`. |
| IDEA-T131 | 2026-11-30 | feature | closed | As an Author, tiers win by cascade layer — Global → Theme → Page → Component — so I never need `!important` to beat a lower tier, and a Component keeps its own look on any page. | built: IDEA-US-E5, verified by `CmsHeadCssLayerTests.LayerOrderStatement_IsEmittedOnceAndFirst_EvenWhenAllTiersAreEmpty`, `CmsHeadCssLayerTests.ComponentLayer_IsDeclaredAfterPageLayer_SoComponentWins… |
| IDEA-T132 | 2026-11-30 | feature | closed | As an Author, saving Untrusted page CSS collapses same-selector duplicate blocks into one without touching anything else, and I am warned about a shorthand that overrides some of its longhands. | built: IDEA-US-E6, verified by `CssConflictMergerTests`, `CssShorthandLinterTests`. |
| IDEA-T133 | 2026-11-30 | feature | closed | Every theme ships an AA light and dark palette with a persistent, flash-free toggle. | built: MAT-T384 spec |
| IDEA-T134 | 2026-11-30 | feature | closed | As a Visitor, every theme has an AA-compliant light and dark palette; the site's default mode applies on first visit, my toggle choice persists, and neither flashes the wrong mode. | built: IDEA-US-N1, verified by no automated test: contrast was checked by hand with a WCAG relative-luminance script against every theme × mode × text/muted/link/button pair. |
| IDEA-T135 | 2026-11-30 | feature | closed | Signed .idea packages install idempotently with whole-number versions, pinned or floating references, history and graceful degradation. | built: MAT-T384 spec |
| IDEA-T136 | 2026-11-30 | feature | closed | Manifest kernel, lossless packing, version resolution, idempotent signed install, NuGet fetch. | built: MAT-T384 spec |
| IDEA-T137 | 2026-11-30 | feature | closed | As a Citizen-Dev, the `.idea` manifest kernel reads and validates with explicit errors, rejecting host assemblies in `bin/` and retired categories. | built: IDEA-US-D1, verified by `ManifestReaderTests`, `ManifestValidatorTests`, `IdeaArchiveReaderTests`. |
| IDEA-T138 | 2026-11-30 | feature | closed | As a Citizen-Dev, packing is reflection-only and lossless/forward-compatible, with SHA-256 integrity and a zip-slip-guarded reader. | built: IDEA-US-D2, verified by `PackerTests`, `ManifestAssetPackerTests`, `Sha256HasherTests`, `PackageExtractorTests`. |
| IDEA-T139 | 2026-11-30 | feature | closed | As an Operator, the whole-number version/collision resolver picks the active version, refuses downgrades, and refuses a compiled-citizen collision without confirmation. | built: IDEA-US-D3, verified by `PackageVersionResolverTests`. |
| IDEA-T140 | 2026-11-30 | feature | closed | As an Operator, installing a `.idea` is idempotent: it registers the `InstalledPackage` row + a mirrored catalog row, retains prior versions on upgrade, soft-disables, and reloads the catalog. | built: IDEA-US-D4, verified by `PackageInstallServiceTests`, `SeedOnInstallTests`. |
| IDEA-T141 | 2026-11-30 | feature | closed | As an Operator, a package blob is kept verbatim in a blob store for re-share/rollback. | built: IDEA-US-D5, verified by `LocalFilePackageBlobStoreTests`. |
| IDEA-T142 | 2026-11-30 | feature | closed | As an Operator, a local folder source discovers packable `.idea` candidates. | built: IDEA-US-D6, verified by `LocalFolderPackageSourceTests`. |
| IDEA-T143 | 2026-11-30 | feature | closed | As an Operator, only a `.idea` signed by the host-trusted certificate installs, whatever path its bytes took. | built: IDEA-US-D7, verified by `PackageSignerTests`; `PackageInstallServiceTests`: `Install_UnsignedPackage_ThrowsPackageSignatureException_NoRowsWritten`, `Install_TamperedPackage_ThrowsPackageSigna… |
| IDEA-T144 | 2026-11-30 | feature | closed | As an Operator, re-publishing the same version with different content is a conflict I am told about, not a silent no-op, while a re-sign of unchanged content is a no-op. | built: IDEA-US-D8, verified by `PackageInstallServiceTests.Install_HashConflict_ThrowsInstallException_AndRaisesAdminInboxAlert`, `PackageInstallServiceTests.Install_SameVersion_SameContent_ReSignedD… |
| IDEA-T145 | 2026-11-30 | feature | closed | As an Operator, a package whose `requires[]` is unmet, or whose `minHostVersion` exceeds the host, is refused with nothing written. | built: IDEA-US-D9, verified by `PackageInstallServiceTests.Requires_Missing_ThrowsInstallException_NoRowsWritten`, `PackageInstallServiceTests.Requires_AllPresent_InstallSucceeds`, `ManifestValidator… |
| IDEA-T146 | 2026-11-30 | feature | closed | As an Operator, an `.idealist` entry not present locally is fetched from a NuGet feed (`MindAttic.Ideas.{Category}.{Key}` at `{n}.0.0`) and cached. | built: IDEA-US-D10, verified by `NuGetIdeaListPackageResolverTests` against a fake fetcher; the live GitHub Packages fetch is not automated. |
| IDEA-T147 | 2026-11-30 | feature | closed | Pinned or floating versions, delete guards, disable reloads, temporal page history. | built: MAT-T384 spec |
| IDEA-T148 | 2026-11-30 | feature | closed | As an Author, I pin a version (`data-version=3`) or float to the highest enabled version (omit it), so I juggle versions only when I care. | built: IDEA-US-B1, verified by `ContentCatalogTests.FindLatest_StillPicksTheHighestVersion`, `PageAssetCollectorTests.PinnedVersion_ResolvesViaFind_FloatingResolvesToHighest`. |
| IDEA-T149 | 2026-11-30 | feature | closed | As an Operator, I cannot delete a version while any page pins it (body tag, `uses[]`, theme pin or `ActivePluginsJson`); a floating reference blocks only when deleting would orphan it. | built: IDEA-US-B2, verified by `ContentLifecycleServiceTests`: `PinnedVersion_AlwaysBlocks_AndListsSlug`, `FloatingReference_BlocksOnlyWhenItWouldOrphan`, `DisabledOrUnpublishedPage_IsNotABlockingRef… |
| IDEA-T150 | 2026-11-30 | feature | closed | As an Operator, disabling a content version reloads the catalog so the tag then resolves as Disabled. | built: IDEA-US-B3, verified by `ContentLifecycleServiceTests.SetEnabledFalse_ReloadsCatalog_SoResolveTagReportsDisabled`. |
| IDEA-T151 | 2026-11-30 | feature | closed | As an Operator, the EF model guards reserved columns and a delete-guard projection, so integrity holds at the data layer. | built: IDEA-US-B4, verified by `CmsModelGuardTests`. |
| IDEA-T152 | 2026-11-30 | feature | closed | As an Operator, I can inspect and roll back to any prior page state via temporal history in the Admin Page History panel. | built: IDEA-US-B5, verified by `PageHistoryServiceTests`: `RestoreAsync_CopiesSnapshotContentFields_OntoCurrentPage`, `RestoreAsync_ReStampsTrust_FromRestoringUserClaims`, `RestoreAsync_NonAdminUser_… |
| IDEA-T153 | 2026-11-30 | feature | closed | Bad references degrade to placeholders and raise deduped inbox messages. | built: MAT-T384 spec |
| IDEA-T154 | 2026-11-30 | feature | closed | As an Operator, a missing/disabled dependency raises a deduped Admin Inbox message that collapses recurrences and reopens after resolution. | built: IDEA-US-C1, verified by `AdminInboxServiceTests`: `RaiseAsync_SameDedupKey_CollapsesToOneRow`, `RaiseAsync_AfterResolve_ReopensToNew`, `UnreadCount_CountsOnlyNew`. |
| IDEA-T155 | 2026-11-30 | feature | closed | As a Visitor, the render thread never throws on a bad reference — it degrades to a placeholder that links to `/admin/upload?missing=<reference>` and fire-and-forgets the alert. | built: IDEA-US-C2, verified by `RenderGuardTests`: `MissingInclude_RendersPlaceholder_AndRaisesOneMissingAlert`, `DisabledInclude_RendersPlaceholder_AndRaisesOneDisabledAlert`, `MissingPlaceholder_Li… |
| IDEA-T156 | 2026-11-30 | feature | closed | The Theme/Plugin/Component taxonomy, per-page plugin choice, nesting and the 53-package library. | built: MAT-T384 spec |
| IDEA-T157 | 2026-11-30 | feature | closed | As an Operator, I pick the Plugins active on a page from a checkbox list in Page Properties, or let the page inherit the site's `plugins.default`; an explicitly empty selection means none. | built: IDEA-US-H1, verified by `EffectivePluginsTests`: `NoSelection_InheritsTheSiteDefaults`, `ExplicitEmptySelection_MeansNoPlugins`, `OwnSelection_Wins`; `ContentLifecycleServiceTests.ActivePlugin… |
| IDEA-T158 | 2026-11-30 | feature | closed | As an Author, I can place `<Plugin.Tooltip />` inline in a page body to activate a Plugin on that page without going through the Admin selection. | built: IDEA-US-H2, verified by `RenderGuardTests.Parse_DottedTag_CollectedWithCorrectKind`, `PageAssetsTests.CompiledPlugin_AllAssetsOf_HarvestsViaActivator`. |
| IDEA-T159 | 2026-11-30 | feature | closed | As a Citizen-Dev, Components nest: a paired tag passes its inner tags to the outer component as `ChildContent`. | built: IDEA-US-H4, verified by `RenderGuardTests.Expander_NestedPascalTags_OuterReceivesInnerAsChildContent`. |
| IDEA-T160 | 2026-11-30 | feature | closed | As a Citizen-Dev, the library's 53 `.idea`s are Themes (7), Plugins (15) and Components (31), each packing clean, and a retired category is a hard validation error. | built: IDEA-US-H5, verified by `ShippedContentValidationTests.EveryShippedPackage_PassesCitizenValidation`, `ManifestValidatorTests.RetiredCategory_IsHardError`. |
| IDEA-T161 | 2026-11-30 | feature | closed | As a Citizen-Dev, a Plugin declares whether it renders before or after the body, and author order is kept within each slot. | built: IDEA-US-H6, verified by `PluginSlotTests`. |
| IDEA-T162 | 2026-11-30 | feature | closed | As a Citizen-Dev, a component can list another page's children (scoped to the site) and read their metadata in one query. | built: IDEA-US-H7, verified by `PageTreeFeatureTests`: `ChildrenOf_PopulatesPageId_SoMetadataCanBeJoined`, `ChildrenOfSlug_ScopedToSite_ReturnsOnlyThatSitesChildren`, `ChildrenOfSlug_UnknownSite_Fall… |
| IDEA-T163 | 2026-11-30 | feature | closed | Managed media, idealist export and import between environments, and one deployment serving several domains. | built: MAT-T384 spec |
| IDEA-T164 | 2026-11-30 | feature | closed | Pluggable media store, streamed upload, cached and ranged delivery, CLI upload and base64 extraction. | built: MAT-T384 spec |
| IDEA-T165 | 2026-11-30 | feature | closed | As an Operator, I can point the CMS at Azure Blob Storage by setting `Media:Provider=azure` (plus `Media:Azure:ConnectionString` or `BlobServiceUri`), and every page keeps working untouched, because `/_media/{uid}` is the contract. An unkn… | built: IDEA-US-I1, verified by `MediaProviderSetupTests.NoConfiguration_KeepsTheLocalDiskStore`, `ProviderAzure_ReplacesTheStoreAndRegistersASigner`, `ProviderAzure_CarriesSignedUrlLifetimeThroughToT… |
| IDEA-T166 | 2026-11-30 | feature | closed | As a Visitor, I can scrub through a video on a page, because `/_media/{uid}` 302s to a short-lived SAS URL and Azure serves the Range requests directly. | built: IDEA-US-I2, verified by `MediaEndpointTests.RedirectsToASignedUrlWhenASignerIsRegistered`, `FallsBackToStreamingWhenTheSignerDeclines`; `AzureBlobMediaStoreIntegrationTests.SignedUrlServesTheB… |
| IDEA-T167 | 2026-11-30 | feature | closed | As an Operator, I can upload a file far larger than memory without the app buffering it. | built: IDEA-US-I3, verified by `LocalDiskMediaStoreTests.Upload_OverThreshold_SpillsToDiskWithIntactBytesAndHash`, `Upload_AtExactlyThreshold_StaysInline`, `ThresholdSpillStreamTests.SpillsOnceAndPre… |
| IDEA-T168 | 2026-11-30 | feature | closed | As a Visitor, a repeat request for an unchanged asset costs no bytes, and a non-inline asset downloads under its real filename. | built: IDEA-US-I4, verified by `MediaEndpointTests.ServesInlinePayloadWithEtagAndRangeSupport`, `RepeatRequestWithMatchingEtagIsNotModified`, `ServesAByteRangeOutOfALargeSpilledPayload`, `NonInlineTy… |
| IDEA-T169 | 2026-11-30 | feature | closed | As an Operator, I can get a video into the CMS from the command line with `--upload-media <file…> [--folder site] [--media-type video] [--dry-run]`. | built: IDEA-US-I5, verified by `UploadMediaCliTests.UploadsAVideoWithTheRightContentTypeAndMediaType`, `UploadsEveryFileUpToTheNextFlag`, `DryRunUploadsNothing`, `MissingFileFailsBeforeUploadingAnyth… |
| IDEA-T170 | 2026-11-30 | feature | closed | As an Operator, `--extract-media` lifts inline base64 images out of page bodies and stylesheets into managed assets, deduplicated by content, leaving undecodable data inline and reported. | built: IDEA-US-I7, verified by `ExtractMediaCliTests`. |
| IDEA-T171 | 2026-11-30 | feature | closed | Idealist export and import that adopts, remaps media, guards trust and installs packages first. | built: MAT-T384 spec |
| IDEA-T172 | 2026-11-30 | feature | closed | As a Maintainer, I can move an authored site between environments, because `--export-idealist` writes pages, settings, per-component metadata and media into one `.idealist` and `--import-idealist` applies it. | built: IDEA-US-K1, verified by `IdeaListTests.RoundTrip_PreservesTheAuthoredPage`, `SlugFilter_ExportsOnlyTheMatchingSubtree`, `PageTree_SurvivesOnParentUid`, `DryRunImport_WritesNothing`. |
| IDEA-T173 | 2026-11-30 | feature | closed | As an Operator, importing into an independently seeded database adopts its pages instead of colliding with them, and importing into another site copies rather than moves. | built: IDEA-US-K2, verified by `IdeaListTests.ImportAdoptsAnIndependentlySeededPage_BySlug_RatherThanDuplicatingIt`, `SecondImportUploadsNothingAndCreatesNothing`, `IntoSite_CopiesThePagesRatherThanM… |
| IDEA-T174 | 2026-11-30 | feature | closed | As an Author, every media reference still resolves after the move, because import rewrites media uids through an old→new map. | built: IDEA-US-K3, verified by `IdeaListTests.MediaUidsAreRemapped_SoEveryReferenceStillResolves`. |
| IDEA-T175 | 2026-11-30 | feature | closed | As an Operator, an idealist cannot silently grant itself raw-markup trust: the import states how many pages carry `Author` trust and `--untrusted` downgrades them. | built: IDEA-US-K4, verified by `IdeaListTests.UntrustedFlag_DowngradesAuthorTrust`, `AnIdeaListFromAFutureFormat_IsRefusedRatherThanPartiallyApplied`, `NotAnIdeaList_IsReportedRatherThanThrowing`. |
| IDEA-T176 | 2026-11-30 | feature | closed | As an Operator, an idealist's Packages install in order before any content, and an unmet page `Uses[]` fails the whole apply with nothing written. | built: IDEA-US-K5, verified by `IdeaListTests.Packages_InstallInListedOrder_LaterEntryCanRequireAnEarlierOne`, `PackagesFailure_AbortsBeforeAnyPageIsWritten`, `PageUsesUnmet_FailsLoudly_NoPartialAppl… |
| IDEA-T177 | 2026-11-30 | feature | closed | As an Operator, a deployment with no idealist configured installs the whole library, and one with an idealist applies it and refuses to start if it fails. | built: IDEA-US-K6, verified by `BootProvisioningTests`. |
| IDEA-T178 | 2026-11-30 | feature | closed | Host bindings pick the site; sites are managed in Admin. | built: MAT-T384 spec |
| IDEA-T179 | 2026-11-30 | feature | closed | As an Operator, one Ideas deployment can serve several domains, because `ISiteResolver` matches the request host against each site's `HostBindings`. | built: IDEA-US-L1, verified by `SiteResolutionTests` — hostname/port/wildcard/catch-all matching, precedence, IPv6 literals, stable tie-breaking. |
| IDEA-T180 | 2026-11-30 | feature | closed | As an Operator, an existing single-site deployment is unaffected, because a site with no bindings still answers every hostname it is the default for. | built: IDEA-US-L2, verified by `SiteResolutionTests.TheExistingSingleSiteInstallIsUnaffected`, `AnUnboundHostFallsBackToTheDefaultSite`. |
| IDEA-T181 | 2026-11-30 | feature | closed | As a Visitor, the right site keeps answering after the page goes interactive, because the host is read from `NavigationManager.BaseUri`. | built: IDEA-US-L3, verified by `SiteResolutionTests.PageHostReadsTheRequestHostFromNavigationManager_NotHttpContext`. |
| IDEA-T182 | 2026-11-30 | feature | closed | As an Admin, I can add and bind a domain without touching SQL in Admin → Sites. | built: IDEA-US-L4, verified by `SiteResolutionTests.CreatingASite_NormalizesItsBindings_AndDoesNotStealDefault`, `TwoSitesCannotClaimTheSameHostname`, `TheDefaultSiteCannotBeDeleted_AndNeitherCanOneT… |
| IDEA-T183 | 2026-11-30 | feature | closed | As a Maintainer, an idealist carries exactly one site and import creates that site by key rather than dumping onto the default. | built: IDEA-US-L5, verified by `IdeaListTests.ExportCarriesOneSite_AndImportCreatesThatSiteRatherThanDumpingOntoTheDefault`, `ExportTakesOnlyTheNamedSitesPages`, `ExportWithAnUnknownSiteKey_FailsRath… |
| IDEA-T184 | 2026-11-30 | feature | closed | The admin panels, the ma-idea CLI, Monaco authoring, sign-in with password reset, and a clean supply chain. | built: MAT-T384 spec |
| IDEA-T185 | 2026-11-30 | feature | closed | ma-idea CLI, content admin, authoring panels, Monaco with completion, save-time warnings. | built: MAT-T384 spec |
| IDEA-T186 | 2026-11-30 | feature | closed | As an Operator, the `ma-idea` CLI can pack / inspect / list / install / verify / sign / nupkg. | built: IDEA-US-F1, verified by CLI in `src/MindAttic.Ideas.Sdk`; pack/validate/sign paths covered by `PackerTests`, `ManifestValidatorTests`, `PackageSignerTests`, `ArgParserTests`. |
| IDEA-T187 | 2026-11-30 | feature | closed | As an Operator, the Admin can enable/disable/guarded-delete content definitions and triage the Admin Inbox under the Admin policy. | built: IDEA-US-F2, verified by `AdminServiceContractTests`, `UsersAdminContractTests`, `IdeasClaimsAugmentorTests`. |
| IDEA-T188 | 2026-11-30 | feature | closed | As an Author, I have a theme picker, a component palette, an Assets panel and a Packages panel (installed blobs with content hash and admin-protected download); roles are managed at `/users`. | built: IDEA-US-F3, verified by `AdminAssignmentTests`: `PluginToken_PinnedVersion_ParsesBack`, `ThemeToken_PinnedVersion_ParsesBack`, `CatalogFilter_Theme_ReturnsOnlyThemes`, `CatalogFilter_Plugin_Re… |
| IDEA-T189 | 2026-11-30 | feature | closed | As a Visitor, a real packed `.idea` renders end-to-end through the running host. | built: IDEA-US-F5, verified by `RenderPipelineTests`: `Install_ThenReload_ThenExpand_ProducesResolvedFrame`, `Install_ThenExpand_UnknownToken_ProducesMissingFrame`; live renders serve `/_ideas/...` m… |
| IDEA-T190 | 2026-11-30 | feature | closed | As a Citizen-Dev, a compiled citizen's declared `StylesheetUrls`/`ScriptUrls` are harvested into `<head>` through the same `PageAssetCollector` path as package citizens. | built: IDEA-US-F6, verified by `PageAssetsTests`: `CompiledPlugin_AllAssetsOf_HarvestsViaActivator`, `CompiledPlugin_UnresolvableType_ReturnsEmpty`, `PackagePlugin_AllAssetsOf_DelegatesToMountedManif… |
| IDEA-T191 | 2026-11-30 | feature | closed | As an Operator, official content lives in the first-party library and standalone frontends collapse into Pages: mindattic.com is the `frontpage` Data page and Legion.Frontend is the `personas` page, whose body is one `<Component.LegionPers… | built: IDEA-US-F7, verified by `SeededPageRenderTests.Seed_CreatesPersonasPage_CollapsingLegionFrontendIntoOneToken`; `/personas` and `/frontpage` render live with zero placeholders. |
| IDEA-T192 | 2026-11-30 | feature | closed | As an Author, I edit pages with Monaco and catalog-driven completion of citizen tags; tag attributes bind to typed `[Parameter]`s. | built: IDEA-US-F8, verified by `MonacoEditorTokenTests`: `IntelliSenseTag_ParsesBackViaIncludeReferenceParser`, `IntelliSenseTag_InsertedInBody_ParsedByIncludeReferenceParser`; `IncludeAttributeCoerc… |
| IDEA-T193 | 2026-11-30 | feature | closed | As an Author, saving a page tells me about unresolved tags, undeclared attributes, badly typed values and anything the sanitizer would strip; a library citizen with unsafe JS/CSS or malformed settings cannot be packed; CI checks every ship… | built: IDEA-US-F9, verified by `PageMarkupValidatorTests`, `CitizenValidatorTests`, `ShippedContentValidationTests.EveryShippedPackage_PassesCitizenValidation`, `ShippedContentValidationTests.EverySe… |
| IDEA-T194 | 2026-11-30 | feature | closed | As a Citizen-Dev, a package that hard-codes its own asset URLs (Cyberspace's circuitboard textures) uses the mount the host serves it under, `/_ideas/{Category}/{key}/{version}`, and every file it names is in its assets; a stale category s… | built: IDEA-US-F11, verified by `ShippedContentValidationTests.EveryShippedPackage_SelfReferencingAssetUrls_MatchItsMountAndExist`, `EveryLibrarySource_SelfReferencingAssetUrls_MatchItsMountAndExist`… |
| IDEA-T195 | 2026-11-30 | feature | closed | MindAttic.Authentication sign-in with the raw-markup claim, and emailed password reset. | built: MAT-T384 spec |
| IDEA-T196 | 2026-11-30 | feature | closed | As an Operator, I sign in via MindAttic.Authentication; the Admin role carries the `Cms.AuthorRawMarkup` claim. | built: IDEA-US-F4, verified by `IdeasClaimsAugmentorTests`, `CmsDbContextAuthModelTests`; see [HOUSE-LAW-7](../../MindAttic.HouseRules.md#HOUSE-LAW-7). |
| IDEA-T197 | 2026-11-30 | feature | closed | As a user who forgot my password, I follow 'Forgot password?' on `/login`, get an emailed link to this site's `/account/reset` page (absolute, from `MindAttic:Auth:Reset:PublicBaseUrl`: `https://localhost:7207` in Development; the company… | built: IDEA-US-F10, verified by `PasswordResetFlowTests.RequestReset_EmailsAnAbsoluteLinkToTheResetPage_WhichResetsThePassword`, `PasswordResetFlowTests.TheResetAndForgotPages_AreAnonymous`, `Passwor… |
| IDEA-T198 | 2026-11-30 | feature | closed | Vendored private packages, a database-free health probe and no known-vulnerable dependency. | built: MAT-T384 spec |
| IDEA-T199 | 2026-11-30 | feature | closed | As a Maintainer, CI can restore and publish this repo without my dev box, because every private MindAttic package is vendored into `lib/local-packages/` and `nuget.config` lists it first. | built: IDEA-US-J1, verified by `DeploymentPackagingTests.EveryReferencedMindAtticPackageIsVendoredForCi`, `NugetConfigListsTheVendoredFeed`, `VendoredPackagesAreTrackedRatherThanGitIgnored`. |
| IDEA-T200 | 2026-11-30 | feature | closed | As an Operator, App Service can tell whether the site is alive, because `/_health` answers 200 without touching the database, as soon as the server listens, and reports whether the boot sequence has finished and which build is running. | built: IDEA-US-J2, verified by `DeploymentPackagingTests.ProductionRequiresItsDataProtectionSettingsByName`, `DeployWorkflowPointsAtProjectsThatExist`, `StartupGateTests.HealthReportsReadinessAndBuil… |
| IDEA-T201 | 2026-11-30 | feature | closed | As a Maintainer, the engine ships with no known-vulnerable dependency, and the security floors cannot be silently reverted. | built: IDEA-US-J3, verified by `DeploymentPackagingTests.SecurityPinnedPackagesAreNotDowngraded`. |
| IDEA-T202 | 2026-11-30 | feature | open | Authors theme, compose and add media to any page without code, on themes proven accessible; then 1.1 is polished and released | — |
| IDEA-T203 | 2026-11-30 | feature | open | An automated test proves every theme and mode meets WCAG AA. | — |
| IDEA-T204 | 2026-11-30 | feature | open | As a Maintainer, I want an automated WCAG contrast test over every library theme in light and dark mode, so that no theme change can quietly drop below AA. | — |
| IDEA-T205 | 2026-11-30 | feature | open | A Theme tag in a page body overrides the page theme for that render. | — |
| IDEA-T206 | 2026-11-30 | feature | open | As an Author, I can place `<Theme.Cyberspace />` inline in a page body to override the page's Theme for that render without changing the Page Properties selection. | — |
| IDEA-T207 | 2026-11-30 | feature | open | /ideas is a Data page built from library components instead of one compiled component. | — |
| IDEA-T208 | 2026-11-30 | feature | open | As a reader, `/ideas` is a Data page composed of discrete components rather than one compiled `Component.IdeasBrochure`, so the brochure can be edited without a redeploy. | — |
| IDEA-T209 | 2026-11-30 | feature | open | Pasted pixels become stored assets, so base64 never reaches a page. | — |
| IDEA-T210 | 2026-11-30 | feature | open | As an Author, I can hand the CMS pixels instead of a file path — paste a base64 image (or a clipboard capture) and have it become a stored asset with a `/_media/{uid}` URL, so base64 never reaches a page. Lands in MindAttic.Media, surfaced… | — |
| IDEA-T211 | 2026-11-30 | feature | open | Fit and finish, docs current, Release on R:, owner sign-off. | — |
| IDEA-T212 | 2026-11-30 | feature | open | As the owner, I want IdeaCms 1.1 polished, documented and deployed, so that the finished CMS is what I run every day. | — |
| IDEA-T213 | 2026-11-30 | chore | closed | IdeaCms stops referencing MindAttic.Storage.Azure and stores files on local disk through MindAttic.Storage | a69b2d4 |
| IDEA-T214 | 2026-12-02 | fix | closed | Account.razor, ChangePassword.razor, ForgotPassword.razor and ResetPassword.razor share /login's same ma-auth-page wrapper and the same root cause IDEA-T38 just fixed there (commit b3501ed): none of them resolve/render the site's theme CSS, so they render unstyled with the browser's default serif heading. Apply the same fix (resolve the current site's default theme via ISiteResolver + IContentCatalog.ResolveTag, render its GlobalCssUrls/ThemeCssUrls via HeadContent) to all four. | 5aaf921 |
| IDEA-T215 | 2026-12-02 | chore | open | Where a non-epic ticket filed without a parent is seated and flagged, so none enters the plan unseated; move its children to where they really belong | — |
| IDEA-T216 | 2026-12-02 | chore | closed | Where a non-epic ticket filed without a parent is seated and flagged, so none enters the plan unseated; move its children to where they really belong | children done |
| IDEA-T217 | 2026-12-02 | fix | wont-do | Fails on main: IdeaCms.Tests.PasswordResetFlowTests.RequestReset_EmailsAnAbsoluteLinkToTheResetPage_WhichResetsThePassword — System.InvalidOperationException : Cannot provide a value for property 'Http' on type 'IdeaCms.Blazor.Components.Pages.ResetPassword'. There is no registered service of type 'Microsoft.AspNetCore.Http.IHttpContextAccessor'. (landed on main since the last green run: tickets IDEA-T214, IDEA-T38, IDEA-T104, IDEA-T49 in 5aaf921 Resolve and render theme CSS on account/password auth pages (IDEA-T214); b3501ed Give /login the site's theme CSS so it stops rendering in the default serif (IDEA-T38); 27bcc08 Repoint local dev fallback at local SQL Server now that Azure SQL is gone (IDEA-T104); 18584e1 Fix IntersectionObserver rootMargin unit in frontpage scroll-reveal (IDEA-T49)) | superseded by IDEA-T218: bisected to 5aaf921 |
| IDEA-T218 | 2026-12-02 | fix | closed | Fails on main: IdeaCms.Tests.PasswordResetFlowTests.RequestReset_EmailsAnAbsoluteLinkToTheResetPage_WhichResetsThePassword — System.InvalidOperationException : Cannot provide a value for property 'Http' on type 'IdeaCms.Blazor.Components.Pages.ResetPassword'. There is no registered service of type 'Microsoft.AspNetCore.Http.IHttpContextAccessor'. (bisected to 5aaf921 "Resolve and render theme CSS on account/password auth pages (IDEA-T214)" on main, reopening IDEA-T214's work: fix what that commit changed so this passes again; bisected from the last green cff6da9 in 3 steps) | 9823d2a |
| IDEA-T219 | 2026-12-03 | chore | closed | The .idea packages run.ps1's deploy rebuilt and re-signed on 2026-12-02 (library/dist and Blazor library copies) and the regenerated USER_STORIES.md view (MAT-T541) | fb830d4 |
| IDEA-T220 | 2026-12-03 | chore | closed | Where a non-epic ticket filed without a parent is seated and flagged, so none enters the plan unseated; move its children to where they really belong | children done |
| IDEA-T221 | 2026-12-03 | fix | closed | Use the Release folder: one flat Release deploy, no C:\Apps or Debug/Release paths (MAT-T550) | 55ca113 |
| IDEA-T222 | 2026-12-03 | chore | closed | Where a non-epic ticket filed without a parent is seated and flagged, so none enters the plan unseated; move its children to where they really belong | children done |
| IDEA-T223 | 2026-12-05 | chore | closed | IdeaCms src/IdeaCms.Core/Data/CmsDbContextFactory.cs, src/IdeaCms.Blazor/appsettings.Development.json, tools/install-library.ps1 and tools/import-frontpage.ps1: the (localdb) defaults go; IdeaCms and IdeaCmsDev come from Vault's ConnectionStrings:IdeaCms / :IdeaCmsDev on mindattic-01 (app_ideacms); a missing entry fails with one line naming it (part of M.ORCH-T3203) | 6e0035a |
| IDEA-T224 | 2026-12-06 | feature | open | Cloud-free codebase works as one: wire its stories together and prove the feature's acceptance end to end | — |
| IDEA-T225 | 2026-12-06 | fix | open | Azure leftovers still live after the 2026-11-26 decommission: .github/workflows/azure-deploy.yml runs on every push to main and tries to deploy to Azure; also demo-reset.yml, infra/main.bicep + webapp.bicep, Key Vault use in DemoAccess.cs, docs naming the removed infra scripts (see note on IDEA-T88). Remove/disable them so nothing targets Azure. | — |
| IDEA-T226 | 2026-12-06 | chore | open | Where a non-epic ticket filed without a parent is seated and flagged, so none enters the plan unseated; move its children to where they really belong | — |
| IDEA-T227 | 2026-12-06 | fix | open | tools/codex.ps1 no longer parses USER_STORIES.md's ticket-table format: BIBLE.digest.md status line reads 'done 0, partial 0, planned 0' (was 77/1/3); also codex doctor fails because the BIBLE cites src/IdeaCms.Abstractions, which no longer exists (found during IDEA-T105) | — |
| IDEA-T228 | 2026-12-07 | feature | open | IdeaCms's authoring app gets an Electron app and a browser build of the same React UI over its ASP.NET host; the Blazor admin and the public sites stay | — |
| IDEA-T229 | 2026-12-07 | feature | wont-do | src/IdeaCms.Blazor exposes the Bridge contract and serves a browser build of the renderer beside its Blazor UI | duplicate of IDEA-T230 (ticket DB timeout during filing) |
| IDEA-T230 | 2026-12-07 | feature | open | src/IdeaCms.Blazor exposes the Bridge contract and serves a browser build of the renderer beside its Blazor UI | — |
| IDEA-T231 | 2026-12-07 | feature | open | src/IdeaCms.Blazor serves the Bridge contract beside its Blazor UI | — |
| IDEA-T232 | 2026-12-07 | feature | open | The host starts with the Bridge mapped, writes its discovery file, answers `hello` and `app.info`, and the Blazor UI still serves every page. | — |
| IDEA-T233 | 2026-12-07 | feature | open | A signed-out connection can call only `app.info` and `auth.*`; after `auth.signIn` the connection carries the user and role-gated methods enforce the Blazor pages' rules. | — |
| IDEA-T234 | 2026-12-07 | feature | open | The same React renderer runs in a browser, served by src/IdeaCms.Blazor | — |
| IDEA-T235 | 2026-12-07 | feature | wont-do | Opening `/app/` on the running host shows the React shell connected to the Bridge, and `/` still shows the Blazor UI. | duplicate of IDEA-T236 (ticket DB timeout during filing) |
| IDEA-T236 | 2026-12-07 | feature | open | Opening `/app/` on the running host shows the React shell connected to the Bridge, and `/` still shows the Blazor UI. | — |
| IDEA-T237 | 2026-12-07 | feature | wont-do | docs/SPEC.md names the Electron app's features and stories | duplicate of IDEA-T239 (ticket DB timeout during filing) |
| IDEA-T238 | 2026-12-07 | feature | wont-do | docs/SPEC.md names the Electron app's features and stories | duplicate of IDEA-T239 (ticket DB timeout during filing) |
| IDEA-T239 | 2026-12-07 | feature | open | docs/SPEC.md names the Electron app's features and stories | — |
| IDEA-T240 | 2026-12-07 | docs | open | docs/SPEC.md carries the Electron app section and nothing else in it changed. | — |
| IDEA-T241 | 2026-12-07 | feature | open | IdeaCms.Electron starts on the kit, finds or starts src/IdeaCms.Blazor, and shows the app's navigation | — |
| IDEA-T242 | 2026-12-07 | feature | open | IdeaCms.Electron opens, connects to the host and shows its navigation | — |
| IDEA-T243 | 2026-12-07 | feature | open | `npm run build` produces main, preload and renderer bundles and `IdeaCms.Electron` opens an empty shell window. | — |
| IDEA-T244 | 2026-12-17 | feature | closed | IdeaCms's MindAttic Apps shortcut opens a Release launcher that starts the server, waits for its port and opens the browser (OpenUrl; part of MAT-T703) | 4d7d3d9 |
| IDEA-T245 | 2026-12-17 | feature | closed | The app's exe carries its own icon (ApplicationIcon on its assets icon), so the taskbar, window and MindAttic Apps shortcut stop showing the stock icon; part of MAT-T703 | de56eab |
| IDEA-T246 | 2026-12-18 | fix | closed | Release pack-all reported failed=4 (Summer, OutfitFont, FromHtml, VideoEmbed); not reproducible on rerun - repacked cleanly, release succeeded, app starts. No code change. | — |
| IDEA-T247 | 2026-12-18 | feature | closed | Tour script: a real scripted tour for the MindAttic TourGroup (AUTO-T88) - browse the idea list, open one idea, show its editor and history; today it only gets the default (scroll the page / show the window for 30 s) | Auto.GamePlay@501df45 |
| IDEA-T248 | 2026-12-23 | fix | closed | docs/overview.md: links with code in their text still point from the repo root (docs/docs/...), so they are broken | 3cfb73d |
