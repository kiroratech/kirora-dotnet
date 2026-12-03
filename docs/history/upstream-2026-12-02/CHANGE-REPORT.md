# Official upstream OpenAPI comparison

Source: https://github.com/kiroratech/openapi
Upstream immutable commit: `3e9f5e1b16cf7af02ee8fa573b14503b13395dfa`.

Classification: **different**. Operation counts: 184 pinned vs 194 upstream. Shared method/path pairs: 184.
API version: `1.0.0` → `1.0.0`; OpenAPI: `3.1.0` → `3.1.0`.

Pinned SHA-256: `b6bec37ca55ab8c0355d94fa608b21a2d8d100dbed8792abc6783c9c6b09bb4d`
Upstream SHA-256: `14c69c71a60151bced237ba4ac19b82707160cfa8e6ba73b64a204bc454291b5`

License byte-identical: True.

## Endpoint-level changes

- Added `GET /v1/events/{eventId}` (`getEvent`).
- Added `GET /v1/sms-connections/{id}` (`getSmsConnection`).
- Added `GET /v1/sms-senders/{id}` (`getSmsSender`).
- Added `GET /v1/sms-sender-groups/{id}` (`getSmsSenderGroup`).
- Added `GET /v1/conversion-goals/metrics` (`listConversionGoalMetrics`).
- Added `GET /v1/sms-connections` (`listSmsConnections`).
- Added `GET /v1/sms-sender-groups` (`listSmsSenderGroups`).
- Added `GET /v1/sms-senders` (`listSmsSenders`).
- Added `GET /v1/reports/transactional/messages` (`listTransactionalMessageReports`).
- Added `POST /v1/sending-domains/{id}/review` (`requestSendingDomainReview`).

Shared operations below include direct changes and transitive referenced-schema changes. Structural filtering excludes descriptions/titles/examples, but preserves schema properties named description/summary. It is a conservative structural comparison, not a general JSON Schema equivalence or automatic breaking-change proof.

- `POST /v1/journeys/{id}/activate` (`activateJourney`): direct structural and/or referenced schema changes.
  Referenced schemas: `ActivateJourneyInput`, `ActivityCondition`, `AttributeCondition`, `BoxedBlock`, `ButtonBlock`, `Columns3Block`, `ColumnsBlock`, `ContactFieldCondition`, `DesignSnapshot`, `DividerBlock`, `EmailBlockStyle`, `EventCondition`, `FooterBlock`, `HeaderBlock`, `HeadingBlock`, `HtmlBlock`, `HtmlSnapshot`, `ImageBlock`, `ImageGroupBlock`, `ImageTextBlock`, `InstallationCondition`, `Journey`, `JourneyStep`, `JourneyTrigger`, `ListBlock`, `ListCondition`, `MenuBlock`, `ProductBlock`, `PushTranslations`, `QuoteBlock`, `RepeatBlock`, `SectionBlock`, `SharedBlockReference`, `SocialBlock`, `SpacerBlock`, `TextBlock`, `TopicCondition`, `VersionComparison`, `VideoBlock`.
  Direct contract pointer: `/operation/x-details`.
- `POST /v1/lists/{id}/contacts` (`addListContacts`): direct structural and/or referenced schema changes.
  Direct contract pointer: `/operation/x-details`.
- `POST /v1/suppressions` (`addSuppressions`): direct structural and/or referenced schema changes.
  Referenced schemas: `AddSuppressionsInput`.
  Direct contract pointer: `/operation/x-details`.
- `POST /v1/campaigns/{id}/archive` (`archiveCampaign`): direct structural and/or referenced schema changes.
  Referenced schemas: `ActivityCondition`, `AttributeCondition`, `BoxedBlock`, `ButtonBlock`, `Campaign`, `CampaignAbTest`, `CampaignContent`, `CampaignDelivery`, `CampaignSchedule`, `Channel`, `Columns3Block`, `ColumnsBlock`, `ContactFieldCondition`, `DividerBlock`, `EmailBlockStyle`, `EmailTranslations`, `EventCondition`, `FooterBlock`, `HeaderBlock`, `HeadingBlock`, `HtmlBlock`, `ImageBlock`, `ImageGroupBlock`, `ImageTextBlock`, `InstallationCondition`, `ListBlock`, `ListCondition`, `MenuBlock`, `ProductBlock`, `PushTranslations`, `QuoteBlock`, `RepeatBlock`, `SectionBlock`, `SharedBlockReference`, `SocialBlock`, `SpacerBlock`, `TextBlock`, `TopicCondition`, `VersionComparison`, `VideoBlock`.
- `POST /v1/forms/{id}/archive` (`archiveForm`): direct structural and/or referenced schema changes.
  Referenced schemas: `Form`, `FormTheme`.
- `POST /v1/campaigns/{id}/cancel` (`cancelCampaign`): direct structural and/or referenced schema changes.
  Referenced schemas: `ActivityCondition`, `AttributeCondition`, `BoxedBlock`, `ButtonBlock`, `Campaign`, `CampaignAbTest`, `CampaignContent`, `CampaignDelivery`, `CampaignSchedule`, `Channel`, `Columns3Block`, `ColumnsBlock`, `ContactFieldCondition`, `DividerBlock`, `EmailBlockStyle`, `EmailTranslations`, `EventCondition`, `FooterBlock`, `HeaderBlock`, `HeadingBlock`, `HtmlBlock`, `ImageBlock`, `ImageGroupBlock`, `ImageTextBlock`, `InstallationCondition`, `ListBlock`, `ListCondition`, `MenuBlock`, `ProductBlock`, `PushTranslations`, `QuoteBlock`, `RepeatBlock`, `SectionBlock`, `SharedBlockReference`, `SocialBlock`, `SpacerBlock`, `TextBlock`, `TopicCondition`, `VersionComparison`, `VideoBlock`.
  Direct contract pointer: `/operation/x-details`.
- `POST /v1/transactional/messages/{id}/cancel` (`cancelScheduledTransactionalMessage`): direct structural and/or referenced schema changes.
  Referenced schemas: `Channel`, `MessageBounce`, `MessageCopy`, `OutboundMessage`, `OutboundSms`.
  Direct contract pointer: `/operation/x-details`.
- `POST /v1/workspaces/{externalId}/cancel-deletion` (`cancelWorkspaceDeletion`): direct structural and/or referenced schema changes.
  Referenced schemas: `Workspace`.
- `POST /v1/sending-domains/{id}/check` (`checkSendingDomain`): direct structural and/or referenced schema changes.
  Referenced schemas: `SendingDomain`, `SendingDomainDnsRecord`.
- `POST /v1/campaigns/{id}/ab-test/winner` (`chooseAbTestWinner`): direct structural and/or referenced schema changes.
  Referenced schemas: `ActivityCondition`, `AttributeCondition`, `BoxedBlock`, `ButtonBlock`, `Campaign`, `CampaignAbTest`, `CampaignContent`, `CampaignDelivery`, `CampaignSchedule`, `Channel`, `Columns3Block`, `ColumnsBlock`, `ContactFieldCondition`, `DividerBlock`, `EmailBlockStyle`, `EmailTranslations`, `EventCondition`, `FooterBlock`, `HeaderBlock`, `HeadingBlock`, `HtmlBlock`, `ImageBlock`, `ImageGroupBlock`, `ImageTextBlock`, `InstallationCondition`, `ListBlock`, `ListCondition`, `MenuBlock`, `ProductBlock`, `PushTranslations`, `QuoteBlock`, `RepeatBlock`, `SectionBlock`, `SharedBlockReference`, `SocialBlock`, `SpacerBlock`, `TextBlock`, `TopicCondition`, `VersionComparison`, `VideoBlock`.
  Direct contract pointer: `/operation/x-details`.
- `POST /v1/campaigns` (`createCampaign`): direct structural and/or referenced schema changes.
  Referenced schemas: `AbTestSettingsInput`, `ActivityCondition`, `ActivityConditionInput`, `AttributeCondition`, `AttributeConditionInput`, `BoxedBlock`, `BoxedBlockInput`, `ButtonBlock`, `ButtonBlockInput`, `Campaign`, `CampaignAbTest`, `CampaignContent`, `CampaignDelivery`, `CampaignDeliveryInput`, `CampaignSchedule`, `Channel`, `ChannelInput`, `Columns3Block`, `Columns3BlockInput`, `ColumnsBlock`, `ColumnsBlockInput`, `ContactFieldCondition`, `ContactFieldConditionInput`, `CreateCampaignInput`, `DesignSnapshotInput`, `DividerBlock`, `DividerBlockInput`, `EmailBlockStyle`, `EmailBlockStyleInput`, `EmailTranslations`, `EventCondition`, `EventConditionInput`, `FooterBlock`, `FooterBlockInput`, `HeaderBlock`, `HeaderBlockInput`, `HeadingBlock`, `HeadingBlockInput`, `HtmlBlock`, `HtmlBlockInput`, `HtmlSnapshotInput`, `ImageBlock`, `ImageBlockInput`, `ImageGroupBlock`, `ImageGroupBlockInput`, `ImageTextBlock`, `ImageTextBlockInput`, `InstallationCondition`, `InstallationConditionInput`, `ListBlock`, `ListBlockInput`, `ListCondition`, `ListConditionInput`, `MenuBlock`, `MenuBlockInput`, `ProductBlock`, `ProductBlockInput`, `PushTranslations`, `PushTranslationsInput`, `QuoteBlock`, `QuoteBlockInput`, `RepeatBlock`, `RepeatBlockInput`, `SectionBlock`, `SectionBlockInput`, `SharedBlockReference`, `SharedBlockReferenceInput`, `SocialBlock`, `SocialBlockInput`, `SpacerBlock`, `SpacerBlockInput`, `TextBlock`, `TextBlockInput`, `TopicCondition`, `TopicConditionInput`, `VersionComparison`, `VersionComparisonInput`, `VideoBlock`, `VideoBlockInput`.
  Direct contract pointer: `/operation/x-details`.
- `POST /v1/conversion-goals` (`createConversionGoal`): direct structural and/or referenced schema changes.
  Referenced schemas: `ConversionGoal`, `CreateConversionGoalInput`.
  Direct contract pointer: `/operation/x-details`.
- `POST /v1/embed-sessions` (`createEmbedSession`): direct structural and/or referenced schema changes.
  Direct contract pointer: `/operation/x-details`.
- `POST /v1/forms` (`createForm`): direct structural and/or referenced schema changes.
  Referenced schemas: `CreateFormInput`, `Form`, `FormFieldInput`, `FormTheme`, `FormThemeInput`.
  Direct contract pointer: `/operation/x-details`.
- `POST /v1/journeys` (`createJourney`): direct structural and/or referenced schema changes.
  Referenced schemas: `ActivityCondition`, `ActivityConditionInput`, `AttributeCondition`, `AttributeConditionInput`, `BoxedBlock`, `BoxedBlockInput`, `ButtonBlock`, `ButtonBlockInput`, `Columns3Block`, `Columns3BlockInput`, `ColumnsBlock`, `ColumnsBlockInput`, `ContactFieldCondition`, `ContactFieldConditionInput`, `CreateJourneyInput`, `DesignSnapshot`, `DesignSnapshotInput`, `DividerBlock`, `DividerBlockInput`, `EmailBlockStyle`, `EmailBlockStyleInput`, `EventCondition`, `EventConditionInput`, `FooterBlock`, `FooterBlockInput`, `HeaderBlock`, `HeaderBlockInput`, `HeadingBlock`, `HeadingBlockInput`, `HtmlBlock`, `HtmlBlockInput`, `HtmlSnapshot`, `HtmlSnapshotInput`, `ImageBlock`, `ImageBlockInput`, `ImageGroupBlock`, `ImageGroupBlockInput`, `ImageTextBlock`, `ImageTextBlockInput`, `InstallationCondition`, `InstallationConditionInput`, `Journey`, `JourneyStep`, `JourneyTrigger`, `JourneyTriggerInput`, `ListBlock`, `ListBlockInput`, `ListCondition`, `ListConditionInput`, `MenuBlock`, `MenuBlockInput`, `ProductBlock`, `ProductBlockInput`, `PushTranslations`, `PushTranslationsInput`, `QuoteBlock`, `QuoteBlockInput`, `RepeatBlock`, `RepeatBlockInput`, `SectionBlock`, `SectionBlockInput`, `SharedBlockReference`, `SharedBlockReferenceInput`, `SocialBlock`, `SocialBlockInput`, `SpacerBlock`, `SpacerBlockInput`, `TextBlock`, `TextBlockInput`, `TopicCondition`, `TopicConditionInput`, `VersionComparison`, `VersionComparisonInput`, `VideoBlock`, `VideoBlockInput`.
  Direct contract pointer: `/operation/x-details`.
- `POST /v1/lists` (`createList`): prose/examples only.
- `POST /v1/messages/exports` (`createMessageExport`): direct structural and/or referenced schema changes.
  Referenced schemas: `Channel`, `ChannelInput`, `MessageExportFilters`, `MessageExportFiltersInput`.
  Direct contract pointer: `/operation/x-details`.
- `POST /v1/segments` (`createSegment`): direct structural and/or referenced schema changes.
  Referenced schemas: `ActivityCondition`, `ActivityConditionInput`, `AttributeCondition`, `AttributeConditionInput`, `ContactFieldCondition`, `ContactFieldConditionInput`, `EventCondition`, `EventConditionInput`, `InstallationCondition`, `InstallationConditionInput`, `ListCondition`, `ListConditionInput`, `Segment`, `TopicCondition`, `TopicConditionInput`, `VersionComparison`, `VersionComparisonInput`.
  Direct contract pointer: `/operation/x-details`.
- `POST /v1/sending-domains` (`createSendingDomain`): direct structural and/or referenced schema changes.
  Referenced schemas: `SendingDomain`, `SendingDomainDnsRecord`.
  Direct contract pointer: `/operation/x-details`.
- `POST /v1/shared-blocks` (`createSharedBlock`): direct structural and/or referenced schema changes.
  Referenced schemas: `ActivityCondition`, `ActivityConditionInput`, `AttributeCondition`, `AttributeConditionInput`, `BoxedBlock`, `BoxedBlockInput`, `ButtonBlock`, `ButtonBlockInput`, `Columns3Block`, `Columns3BlockInput`, `ColumnsBlock`, `ColumnsBlockInput`, `ContactFieldCondition`, `ContactFieldConditionInput`, `CreateSharedBlockInput`, `DividerBlock`, `DividerBlockInput`, `EmailBlockStyle`, `EmailBlockStyleInput`, `EventCondition`, `EventConditionInput`, `FooterBlock`, `FooterBlockInput`, `HeaderBlock`, `HeaderBlockInput`, `HeadingBlock`, `HeadingBlockInput`, `HtmlBlock`, `HtmlBlockInput`, `ImageBlock`, `ImageBlockInput`, `ImageGroupBlock`, `ImageGroupBlockInput`, `ImageTextBlock`, `ImageTextBlockInput`, `InstallationCondition`, `InstallationConditionInput`, `ListBlock`, `ListBlockInput`, `ListCondition`, `ListConditionInput`, `MenuBlock`, `MenuBlockInput`, `ProductBlock`, `ProductBlockInput`, `QuoteBlock`, `QuoteBlockInput`, `RepeatBlock`, `RepeatBlockInput`, `SectionBlock`, `SectionBlockInput`, `SharedBlock`, `SharedBlockReference`, `SharedBlockReferenceInput`, `SocialBlock`, `SocialBlockInput`, `SpacerBlock`, `SpacerBlockInput`, `TextBlock`, `TextBlockInput`, `TopicCondition`, `TopicConditionInput`, `VersionComparison`, `VersionComparisonInput`, `VideoBlock`, `VideoBlockInput`.
  Direct contract pointer: `/operation/x-details`.
- `POST /v1/tags` (`createTag`): direct structural and/or referenced schema changes.
  Direct contract pointer: `/operation/x-details`.
- `POST /v1/templates` (`createTemplate`): direct structural and/or referenced schema changes.
  Referenced schemas: `ActivityCondition`, `ActivityConditionInput`, `AttributeCondition`, `AttributeConditionInput`, `BoxedBlock`, `BoxedBlockInput`, `ButtonBlock`, `ButtonBlockInput`, `Columns3Block`, `Columns3BlockInput`, `ColumnsBlock`, `ColumnsBlockInput`, `ContactFieldCondition`, `ContactFieldConditionInput`, `CreateDesignTemplateInput`, `CreateHtmlTemplateInput`, `DesignSnapshot`, `DesignSnapshotInput`, `DesignTemplate`, `DividerBlock`, `DividerBlockInput`, `EmailBlockStyle`, `EmailBlockStyleInput`, `EventCondition`, `EventConditionInput`, `FooterBlock`, `FooterBlockInput`, `HeaderBlock`, `HeaderBlockInput`, `HeadingBlock`, `HeadingBlockInput`, `HtmlBlock`, `HtmlBlockInput`, `HtmlSnapshot`, `HtmlSnapshotInput`, `HtmlTemplate`, `ImageBlock`, `ImageBlockInput`, `ImageGroupBlock`, `ImageGroupBlockInput`, `ImageTextBlock`, `ImageTextBlockInput`, `InstallationCondition`, `InstallationConditionInput`, `ListBlock`, `ListBlockInput`, `ListCondition`, `ListConditionInput`, `MenuBlock`, `MenuBlockInput`, `ProductBlock`, `ProductBlockInput`, `QuoteBlock`, `QuoteBlockInput`, `RepeatBlock`, `RepeatBlockInput`, `SectionBlock`, `SectionBlockInput`, `SharedBlockReference`, `SharedBlockReferenceInput`, `SocialBlock`, `SocialBlockInput`, `SpacerBlock`, `SpacerBlockInput`, `TemplateTranslations`, `TextBlock`, `TextBlockInput`, `TopicCondition`, `TopicConditionInput`, `TransactionalDefaults`, `VersionComparison`, `VersionComparisonInput`, `VideoBlock`, `VideoBlockInput`.
  Direct contract pointer: `/operation/x-details`.
- `POST /v1/topics` (`createTopic`): direct structural and/or referenced schema changes.
  Direct contract pointer: `/operation/x-details`.
- `POST /v1/webhooks` (`createWebhook`): direct structural and/or referenced schema changes.
  Referenced schemas: `CreateWebhookInput`, `CreatedWebhook`.
  Direct contract pointer: `/operation/x-details`.
- `POST /v1/workspaces` (`createWorkspace`): direct structural and/or referenced schema changes.
  Referenced schemas: `CreateWorkspaceInput`, `Workspace`.
  Direct contract pointer: `/operation/x-details`.
- `PUT /v1/events/catalog/{name}` (`defineEventName`): direct structural and/or referenced schema changes.
  Referenced schemas: `EventName`.
  Direct contract pointer: `/operation/x-details`.
- `DELETE /v1/assets/{id}` (`deleteAsset`): direct structural and/or referenced schema changes.
  Direct contract pointer: `/operation/x-details`.
- `DELETE /v1/campaigns/{id}` (`deleteCampaign`): prose/examples only.
- `DELETE /v1/contacts/{id}` (`deleteContact`): direct structural and/or referenced schema changes.
  Direct contract pointer: `/operation/parameters/0/schema/x-details`.
  Direct contract pointer: `/operation/x-details`.
- `POST /v1/contacts/delete` (`deleteContacts`): direct structural and/or referenced schema changes.
  Direct contract pointer: `/operation/x-details`.
- `DELETE /v1/conversion-goals/{id}` (`deleteConversionGoal`): direct structural and/or referenced schema changes.
  Direct contract pointer: `/operation/x-details`.
- `DELETE /v1/events/catalog/{name}` (`deleteEventName`): direct structural and/or referenced schema changes.
  Direct contract pointer: `/operation/x-details`.
- `DELETE /v1/forms/{id}` (`deleteForm`): direct structural and/or referenced schema changes.
  Direct contract pointer: `/operation/x-details`.
- `DELETE /v1/journeys/{id}` (`deleteJourney`): direct structural and/or referenced schema changes.
  Direct contract pointer: `/operation/x-details`.
- `DELETE /v1/lists/{id}` (`deleteList`): direct structural and/or referenced schema changes.
  Direct contract pointer: `/operation/x-details`.
- `POST /v1/lists/{id}/contacts/delete` (`deleteListContacts`): direct structural and/or referenced schema changes.
  Direct contract pointer: `/operation/x-details`.
- `DELETE /v1/contacts/{id}/installations/{externalInstallationId}` (`deletePushInstallation`): direct structural and/or referenced schema changes.
  Direct contract pointer: `/operation/parameters/0/schema/x-details`.
  Direct contract pointer: `/operation/x-details`.
- `DELETE /v1/segments/{id}` (`deleteSegment`): direct structural and/or referenced schema changes.
  Direct contract pointer: `/operation/x-details`.
- `DELETE /v1/sending-domains/{id}` (`deleteSendingDomain`): direct structural and/or referenced schema changes.
  Direct contract pointer: `/operation/x-details`.
- `DELETE /v1/shared-blocks/{id}` (`deleteSharedBlock`): direct structural and/or referenced schema changes.
  Direct contract pointer: `/operation/x-details`.
- `POST /v1/suppressions/delete` (`deleteSuppressions`): direct structural and/or referenced schema changes.
  Referenced schemas: `DeleteSuppressionsInput`.
  Direct contract pointer: `/operation/x-details`.
- `DELETE /v1/tags/{id}` (`deleteTag`): direct structural and/or referenced schema changes.
  Direct contract pointer: `/operation/x-details`.
- `DELETE /v1/templates/{id}` (`deleteTemplate`): direct structural and/or referenced schema changes.
  Direct contract pointer: `/operation/x-details`.
- `DELETE /v1/topics/{id}` (`deleteTopic`): direct structural and/or referenced schema changes.
  Direct contract pointer: `/operation/x-details`.
- `DELETE /v1/webhooks/{id}` (`deleteWebhook`): direct structural and/or referenced schema changes.
  Direct contract pointer: `/operation/x-details`.
- `DELETE /v1/workspaces/{externalId}` (`deleteWorkspace`): direct structural and/or referenced schema changes.
  Referenced schemas: `Workspace`.
  Direct contract pointer: `/operation/x-details`.
- `PUT /v1/attributes/{key}` (`describeAttribute`): direct structural and/or referenced schema changes.
  Direct contract pointer: `/operation/parameters/0/schema/x-details`.
  Direct contract pointer: `/operation/x-details`.
- `GET /v1/messages/exports/{id}/download` (`downloadMessageExport`): prose/examples only.
- `POST /v1/campaigns/{id}/duplicate` (`duplicateCampaign`): direct structural and/or referenced schema changes.
  Referenced schemas: `ActivityCondition`, `AttributeCondition`, `BoxedBlock`, `ButtonBlock`, `Campaign`, `CampaignAbTest`, `CampaignContent`, `CampaignDelivery`, `CampaignSchedule`, `Channel`, `Columns3Block`, `ColumnsBlock`, `ContactFieldCondition`, `DividerBlock`, `EmailBlockStyle`, `EmailTranslations`, `EventCondition`, `FooterBlock`, `HeaderBlock`, `HeadingBlock`, `HtmlBlock`, `ImageBlock`, `ImageGroupBlock`, `ImageTextBlock`, `InstallationCondition`, `ListBlock`, `ListCondition`, `MenuBlock`, `ProductBlock`, `PushTranslations`, `QuoteBlock`, `RepeatBlock`, `SectionBlock`, `SharedBlockReference`, `SocialBlock`, `SpacerBlock`, `TextBlock`, `TopicCondition`, `VersionComparison`, `VideoBlock`.
  Direct contract pointer: `/operation/x-details`.
- `POST /v1/journeys/{id}/duplicate` (`duplicateJourney`): direct structural and/or referenced schema changes.
  Referenced schemas: `ActivityCondition`, `AttributeCondition`, `BoxedBlock`, `ButtonBlock`, `Columns3Block`, `ColumnsBlock`, `ContactFieldCondition`, `DesignSnapshot`, `DividerBlock`, `EmailBlockStyle`, `EventCondition`, `FooterBlock`, `HeaderBlock`, `HeadingBlock`, `HtmlBlock`, `HtmlSnapshot`, `ImageBlock`, `ImageGroupBlock`, `ImageTextBlock`, `InstallationCondition`, `Journey`, `JourneyStep`, `JourneyTrigger`, `ListBlock`, `ListCondition`, `MenuBlock`, `ProductBlock`, `PushTranslations`, `QuoteBlock`, `RepeatBlock`, `SectionBlock`, `SharedBlockReference`, `SocialBlock`, `SpacerBlock`, `TextBlock`, `TopicCondition`, `VersionComparison`, `VideoBlock`.
  Direct contract pointer: `/operation/x-details`.
- `POST /v1/templates/{id}/duplicate` (`duplicateTemplate`): direct structural and/or referenced schema changes.
  Referenced schemas: `ActivityCondition`, `AttributeCondition`, `BoxedBlock`, `ButtonBlock`, `Columns3Block`, `ColumnsBlock`, `ContactFieldCondition`, `DesignSnapshot`, `DesignTemplate`, `DividerBlock`, `EmailBlockStyle`, `EventCondition`, `FooterBlock`, `HeaderBlock`, `HeadingBlock`, `HtmlBlock`, `HtmlSnapshot`, `HtmlTemplate`, `ImageBlock`, `ImageGroupBlock`, `ImageTextBlock`, `InstallationCondition`, `ListBlock`, `ListCondition`, `MenuBlock`, `ProductBlock`, `QuoteBlock`, `RepeatBlock`, `SectionBlock`, `SharedBlockReference`, `SocialBlock`, `SpacerBlock`, `TemplateTranslations`, `TextBlock`, `TopicCondition`, `TransactionalDefaults`, `VersionComparison`, `VideoBlock`.
  Direct contract pointer: `/operation/x-details`.
- `POST /v1/journeys/{id}/end` (`endJourney`): direct structural and/or referenced schema changes.
  Referenced schemas: `ActivityCondition`, `AttributeCondition`, `BoxedBlock`, `ButtonBlock`, `Columns3Block`, `ColumnsBlock`, `ContactFieldCondition`, `DesignSnapshot`, `DividerBlock`, `EmailBlockStyle`, `EndedJourney`, `EventCondition`, `FooterBlock`, `HeaderBlock`, `HeadingBlock`, `HtmlBlock`, `HtmlSnapshot`, `ImageBlock`, `ImageGroupBlock`, `ImageTextBlock`, `InstallationCondition`, `JourneyStep`, `JourneyTrigger`, `ListBlock`, `ListCondition`, `MenuBlock`, `ProductBlock`, `PushTranslations`, `QuoteBlock`, `RepeatBlock`, `SectionBlock`, `SharedBlockReference`, `SocialBlock`, `SpacerBlock`, `TextBlock`, `TopicCondition`, `VersionComparison`, `VideoBlock`.
  Direct contract pointer: `/operation/x-details`.
- `GET /v1/assets/{id}/usage` (`getAssetUsage`): direct structural and/or referenced schema changes.
  Referenced schemas: `AssetUsage`.
  Direct contract pointer: `/operation/x-details`.
- `GET /v1/brand-kit` (`getBrandKit`): direct structural and/or referenced schema changes.
  Direct contract pointer: `/operation/x-details`.
- `GET /v1/campaigns/{id}` (`getCampaign`): direct structural and/or referenced schema changes.
  Referenced schemas: `ActivityCondition`, `AttributeCondition`, `BoxedBlock`, `ButtonBlock`, `Campaign`, `CampaignAbTest`, `CampaignContent`, `CampaignDelivery`, `CampaignSchedule`, `Channel`, `Columns3Block`, `ColumnsBlock`, `ContactFieldCondition`, `DividerBlock`, `EmailBlockStyle`, `EmailTranslations`, `EventCondition`, `FooterBlock`, `HeaderBlock`, `HeadingBlock`, `HtmlBlock`, `ImageBlock`, `ImageGroupBlock`, `ImageTextBlock`, `InstallationCondition`, `ListBlock`, `ListCondition`, `MenuBlock`, `ProductBlock`, `PushTranslations`, `QuoteBlock`, `RepeatBlock`, `SectionBlock`, `SharedBlockReference`, `SocialBlock`, `SpacerBlock`, `TextBlock`, `TopicCondition`, `VersionComparison`, `VideoBlock`.
- `GET /v1/campaigns/{id}/breakdown` (`getCampaignBreakdown`): direct structural and/or referenced schema changes.
  Referenced schemas: `CampaignBreakdown`.
  Direct contract pointer: `/operation/parameters`.
  Direct contract pointer: `/operation/x-details`.
- `GET /v1/campaigns/{id}/eligibility` (`getCampaignEligibility`): direct structural and/or referenced schema changes.
  Referenced schemas: `CampaignBlocker`, `CampaignEligibility`, `EmailBlocker`, `EmailEligibility`, `SmsBlocker`, `SmsCampaignEstimate`, `SmsEligibility`, `SmsProviderBalance`.
  Direct contract pointer: `/operation/x-details`.
- `GET /v1/campaigns/{id}/metrics` (`getCampaignMetrics`): direct structural and/or referenced schema changes.
  Referenced schemas: `AbTestVersionResult`, `CampaignMessageCounts`, `CampaignMetrics`, `CampaignPushMessageCounts`, `CampaignSmsMessageCounts`, `ConvertedRevenue`, `DeliverabilityHealth`, `DeliverabilityLimits`, `EmailLanguageCounts`.
  Direct contract pointer: `/operation/x-details`.
- `GET /v1/campaigns/{id}/series` (`getCampaignSeries`): direct structural and/or referenced schema changes.
  Referenced schemas: `CampaignSeries`.
  Direct contract pointer: `/operation/parameters/1/schema/x-details`.
  Direct contract pointer: `/operation/parameters/2/schema/x-details`.
  Direct contract pointer: `/operation/x-details`.
- `GET /v1/contacts/{id}` (`getContact`): direct structural and/or referenced schema changes.
  Referenced schemas: `ContactConsent`, `ContactDetail`, `ContactPredictedValue`, `ContactPurchaseCycle`, `ContactRecordSource`, `ContactRfm`.
  Direct contract pointer: `/operation/parameters/0/schema/x-details`.
- `GET /v1/contacts/{id}/export` (`getContactExport`): direct structural and/or referenced schema changes.
  Referenced schemas: `Channel`, `ContactConsent`, `ContactDataExport`, `ContactDetail`, `ContactPredictedValue`, `ContactPurchaseCycle`, `ContactRecordSource`, `ContactRfm`.
  Direct contract pointer: `/operation/parameters/0/schema/x-details`.
  Direct contract pointer: `/operation/x-details`.
- `GET /v1/conversion-goals/{id}/metrics` (`getConversionGoalMetrics`): direct structural and/or referenced schema changes.
  Referenced schemas: `ConversionGoalMetrics`.
  Direct contract pointer: `/operation/parameters/0/schema/x-details`.
  Direct contract pointer: `/operation/parameters/1/schema/x-details`.
  Direct contract pointer: `/operation/x-details`.
- `GET /v1/events/series` (`getEventSeries`): direct structural and/or referenced schema changes.
  Direct contract pointer: `/operation/parameters/2/schema/x-details`.
  Direct contract pointer: `/operation/parameters/3/schema/x-details`.
  Direct contract pointer: `/operation/x-details`.
- `GET /v1/events/summary` (`getEventSummary`): direct structural and/or referenced schema changes.
  Referenced schemas: `EventSummary`.
  Direct contract pointer: `/operation/x-details`.
- `GET /v1/forms/{id}` (`getForm`): direct structural and/or referenced schema changes.
  Referenced schemas: `Form`, `FormTheme`.
- `GET /v1/forms/{id}/metrics` (`getFormMetrics`): direct structural and/or referenced schema changes.
  Direct contract pointer: `/operation/parameters/0/schema/x-details`.
  Direct contract pointer: `/operation/parameters/1/schema/x-details`.
- `POST /v1/reports/funnel` (`getFunnelReport`): direct structural and/or referenced schema changes.
  Referenced schemas: `BreakdownInput`, `FunnelDefinitionInput`, `FunnelReport`.
  Direct contract pointer: `/operation/x-details`.
- `GET /v1/journeys/{id}` (`getJourney`): direct structural and/or referenced schema changes.
  Referenced schemas: `ActivityCondition`, `AttributeCondition`, `BoxedBlock`, `ButtonBlock`, `Columns3Block`, `ColumnsBlock`, `ContactFieldCondition`, `DesignSnapshot`, `DividerBlock`, `EmailBlockStyle`, `EventCondition`, `FooterBlock`, `HeaderBlock`, `HeadingBlock`, `HtmlBlock`, `HtmlSnapshot`, `ImageBlock`, `ImageGroupBlock`, `ImageTextBlock`, `InstallationCondition`, `Journey`, `JourneyStep`, `JourneyTrigger`, `ListBlock`, `ListCondition`, `MenuBlock`, `ProductBlock`, `PushTranslations`, `QuoteBlock`, `RepeatBlock`, `SectionBlock`, `SharedBlockReference`, `SocialBlock`, `SpacerBlock`, `TextBlock`, `TopicCondition`, `VersionComparison`, `VideoBlock`.
- `GET /v1/journeys/{id}/activation-check` (`getJourneyActivationCheck`): direct structural and/or referenced schema changes.
  Referenced schemas: `ErrorCode`, `JourneyActivationIssue`.
  Direct contract pointer: `/operation/x-details`.
- `GET /v1/journeys/{id}/metrics` (`getJourneyMetrics`): direct structural and/or referenced schema changes.
  Referenced schemas: `JourneyEmailCounts`, `JourneyMetrics`, `JourneySmsCounts`.
  Direct contract pointer: `/operation/parameters/0/schema/x-details`.
  Direct contract pointer: `/operation/parameters/1/schema/x-details`.
  Direct contract pointer: `/operation/x-details`.
- `GET /v1/journeys/{id}/step-metrics` (`getJourneyStepMetrics`): direct structural and/or referenced schema changes.
  Referenced schemas: `EmailLanguageCounts`, `JourneyEmailCounts`, `JourneySmsCounts`, `JourneyStepMetrics`.
  Direct contract pointer: `/operation/parameters/0/schema/x-details`.
  Direct contract pointer: `/operation/parameters/1/schema/x-details`.
  Direct contract pointer: `/operation/parameters/2/schema/enum`.
  Direct contract pointer: `/operation/parameters/2/schema/type`.
  Direct contract pointer: `/operation/x-details`.
- `GET /v1/lists/{id}` (`getList`): prose/examples only.
- `GET /v1/lists/{id}/usage` (`getListUsage`): direct structural and/or referenced schema changes.
  Direct contract pointer: `/operation/x-details`.
- `GET /v1/me` (`getMe`): direct structural and/or referenced schema changes.
  Referenced schemas: `ApiCaller`.
  Direct contract pointer: `/operation/x-details`.
- `GET /v1/messages/{id}` (`getMessage`): direct structural and/or referenced schema changes.
  Referenced schemas: `Channel`, `MessageBounce`, `MessageCopy`, `OutboundMessage`, `OutboundSms`.
- `GET /v1/messages/{id}/content` (`getMessageContent`): direct structural and/or referenced schema changes.
  Referenced schemas: `Channel`, `MessageContent`, `MessageSmsContent`, `PushTranslations`.
  Direct contract pointer: `/operation/x-details`.
- `GET /v1/messages/exports/{id}` (`getMessageExport`): direct structural and/or referenced schema changes.
  Referenced schemas: `Channel`, `MessageExportFilters`.
  Direct contract pointer: `/operation/x-details`.
- `GET /v1/reports/overview` (`getOverviewReport`): direct structural and/or referenced schema changes.
  Referenced schemas: `ConvertedRevenue`, `DeliverabilityHealth`, `DeliverabilityLimits`, `Overview`, `OverviewCounts`, `OverviewSmsCounts`.
  Direct contract pointer: `/operation/parameters/0/schema/x-details`.
  Direct contract pointer: `/operation/parameters/1/schema/x-details`.
  Direct contract pointer: `/operation/parameters/2/schema/x-details`.
  Direct contract pointer: `/operation/x-details`.
- `GET /v1/reports/rfm` (`getRfmSummary`): direct structural and/or referenced schema changes.
  Referenced schemas: `RfmSummary`.
  Direct contract pointer: `/operation/x-details`.
- `GET /v1/segments/{id}` (`getSegment`): direct structural and/or referenced schema changes.
  Referenced schemas: `ActivityCondition`, `AttributeCondition`, `ContactFieldCondition`, `EventCondition`, `InstallationCondition`, `ListCondition`, `Segment`, `TopicCondition`, `VersionComparison`.
- `GET /v1/segments/{id}/size-history` (`getSegmentSizeHistory`): direct structural and/or referenced schema changes.
  Direct contract pointer: `/operation/parameters/0/schema/x-details`.
  Direct contract pointer: `/operation/parameters/1/schema/x-details`.
  Direct contract pointer: `/operation/x-details`.
- `GET /v1/segments/{id}/usage` (`getSegmentUsage`): direct structural and/or referenced schema changes.
  Direct contract pointer: `/operation/x-details`.
- `GET /v1/sending-domains/{id}` (`getSendingDomain`): direct structural and/or referenced schema changes.
  Referenced schemas: `SendingDomain`, `SendingDomainDnsRecord`.
- `GET /v1/sending-domains/{id}/usage` (`getSendingDomainUsage`): direct structural and/or referenced schema changes.
  Direct contract pointer: `/operation/x-details`.
- `GET /v1/shared-blocks/{id}` (`getSharedBlock`): direct structural and/or referenced schema changes.
  Referenced schemas: `ActivityCondition`, `AttributeCondition`, `BoxedBlock`, `ButtonBlock`, `Columns3Block`, `ColumnsBlock`, `ContactFieldCondition`, `DividerBlock`, `EmailBlockStyle`, `EventCondition`, `FooterBlock`, `HeaderBlock`, `HeadingBlock`, `HtmlBlock`, `ImageBlock`, `ImageGroupBlock`, `ImageTextBlock`, `InstallationCondition`, `ListBlock`, `ListCondition`, `MenuBlock`, `ProductBlock`, `QuoteBlock`, `RepeatBlock`, `SectionBlock`, `SharedBlock`, `SharedBlockReference`, `SocialBlock`, `SpacerBlock`, `TextBlock`, `TopicCondition`, `VersionComparison`, `VideoBlock`.
- `GET /v1/shared-blocks/{id}/usage` (`getSharedBlockUsage`): direct structural and/or referenced schema changes.
  Referenced schemas: `SharedBlockUsage`.
  Direct contract pointer: `/operation/x-details`.
- `GET /v1/templates/{id}` (`getTemplate`): direct structural and/or referenced schema changes.
  Referenced schemas: `ActivityCondition`, `AttributeCondition`, `BoxedBlock`, `ButtonBlock`, `Columns3Block`, `ColumnsBlock`, `ContactFieldCondition`, `DesignSnapshot`, `DesignTemplate`, `DividerBlock`, `EmailBlockStyle`, `EventCondition`, `FooterBlock`, `HeaderBlock`, `HeadingBlock`, `HtmlBlock`, `HtmlSnapshot`, `HtmlTemplate`, `ImageBlock`, `ImageGroupBlock`, `ImageTextBlock`, `InstallationCondition`, `ListBlock`, `ListCondition`, `MenuBlock`, `ProductBlock`, `QuoteBlock`, `RepeatBlock`, `SectionBlock`, `SharedBlockReference`, `SocialBlock`, `SpacerBlock`, `TemplateTranslations`, `TextBlock`, `TopicCondition`, `TransactionalDefaults`, `VersionComparison`, `VideoBlock`.
- `GET /v1/templates/gallery` (`getTemplateGallery`): direct structural and/or referenced schema changes.
  Referenced schemas: `ActivityCondition`, `AttributeCondition`, `BoxedBlock`, `ButtonBlock`, `Columns3Block`, `ColumnsBlock`, `ContactFieldCondition`, `DividerBlock`, `EmailBlockStyle`, `EventCondition`, `FooterBlock`, `HeaderBlock`, `HeadingBlock`, `HtmlBlock`, `ImageBlock`, `ImageGroupBlock`, `ImageTextBlock`, `InstallationCondition`, `ListBlock`, `ListCondition`, `MenuBlock`, `ProductBlock`, `QuoteBlock`, `RepeatBlock`, `SectionBlock`, `SharedBlockReference`, `SocialBlock`, `SpacerBlock`, `TemplateGallery`, `TextBlock`, `TopicCondition`, `VersionComparison`, `VideoBlock`.
  Direct contract pointer: `/operation/x-details`.
- `GET /v1/templates/{id}/versions/{version}` (`getTemplateVersion`): direct structural and/or referenced schema changes.
  Referenced schemas: `ActivityCondition`, `AttributeCondition`, `BoxedBlock`, `ButtonBlock`, `Columns3Block`, `ColumnsBlock`, `ContactFieldCondition`, `DesignSnapshot`, `DesignTemplateVersion`, `DividerBlock`, `EmailBlockStyle`, `EventCondition`, `FooterBlock`, `HeaderBlock`, `HeadingBlock`, `HtmlBlock`, `HtmlSnapshot`, `HtmlTemplateVersion`, `ImageBlock`, `ImageGroupBlock`, `ImageTextBlock`, `InstallationCondition`, `ListBlock`, `ListCondition`, `MenuBlock`, `ProductBlock`, `QuoteBlock`, `RepeatBlock`, `SectionBlock`, `SharedBlockReference`, `SocialBlock`, `SpacerBlock`, `TemplateTranslations`, `TextBlock`, `TopicCondition`, `TransactionalDefaults`, `VersionComparison`, `VideoBlock`.
  Direct contract pointer: `/operation/x-details`.
- `GET /v1/topics/{id}` (`getTopic`): prose/examples only.
- `GET /v1/reports/transactional` (`getTransactionalReport`): direct structural and/or referenced schema changes.
  Referenced schemas: `TransactionalChannelTotals`, `TransactionalCounts`, `TransactionalReport`, `TransactionalSmsCounts`.
  Direct contract pointer: `/operation/parameters/0/schema/x-details`.
  Direct contract pointer: `/operation/parameters/1/schema/x-details`.
  Direct contract pointer: `/operation/x-details`.
- `GET /v1/webhooks/{id}` (`getWebhook`): direct structural and/or referenced schema changes.
  Referenced schemas: `Webhook`.
- `GET /v1/webhooks/deliveries/{id}` (`getWebhookDelivery`): direct structural and/or referenced schema changes.
  Referenced schemas: `WebhookDelivery`.
- `GET /v1/workspaces/{externalId}` (`getWorkspace`): direct structural and/or referenced schema changes.
  Referenced schemas: `Workspace`.
- `POST /v1/contacts/identify` (`identifyContact`): direct structural and/or referenced schema changes.
  Referenced schemas: `ContactConsent`, `ContactDetail`, `ContactPredictedValue`, `ContactPurchaseCycle`, `ContactRecordSource`, `ContactRfm`, `IdentifyContactInput`, `SetContactConsentInput`, `TopicChoiceInput`.
  Direct contract pointer: `/operation/x-details`.
- `POST /v1/contacts/batch` (`identifyContactsBatch`): direct structural and/or referenced schema changes.
  Referenced schemas: `ContactConsent`, `ContactDetail`, `ContactPredictedValue`, `ContactPurchaseCycle`, `ContactRecordSource`, `ContactRfm`, `ErrorCode`, `IdentifyContactInput`, `SetContactConsentInput`, `TopicChoiceInput`.
  Direct contract pointer: `/operation/x-details`.
- `POST /v1/assets/import` (`importAsset`): direct structural and/or referenced schema changes.
  Referenced schemas: `Asset`, `ImportAssetInput`.
  Direct contract pointer: `/operation/x-details`.
- `GET /v1/assets` (`listAssets`): direct structural and/or referenced schema changes.
  Referenced schemas: `Asset`.
- `GET /v1/attributes/{key}/values` (`listAttributeValues`): direct structural and/or referenced schema changes.
  Direct contract pointer: `/operation/parameters/2/schema/x-details`.
  Direct contract pointer: `/operation/x-details`.
- `GET /v1/attributes` (`listAttributes`): direct structural and/or referenced schema changes.
  Direct contract pointer: `/operation/x-details`.
- `GET /v1/campaigns/{id}/links` (`listCampaignLinks`): direct structural and/or referenced schema changes.
  Referenced schemas: `CampaignLink`.
  Direct contract pointer: `/operation/x-details`.
- `GET /v1/reports/campaigns` (`listCampaignReports`): direct structural and/or referenced schema changes.
  Referenced schemas: `CampaignPerformance`, `Channel`, `ConvertedRevenue`.
  Direct contract pointer: `/operation/parameters/2/schema/x-details`.
  Direct contract pointer: `/operation/parameters/3/schema/x-details`.
  Direct contract pointer: `/operation/x-details`.
- `GET /v1/campaigns` (`listCampaigns`): direct structural and/or referenced schema changes.
  Referenced schemas: `ActivityCondition`, `AttributeCondition`, `CampaignListItem`, `CampaignSchedule`, `Channel`, `ContactFieldCondition`, `EventCondition`, `InstallationCondition`, `ListCondition`, `TopicCondition`, `VersionComparison`.
  Direct contract pointer: `/operation/parameters/4/schema/default`.
  Direct contract pointer: `/operation/parameters/4/schema/enum`.
  Direct contract pointer: `/operation/parameters/4/schema/type`.
  Direct contract pointer: `/operation/parameters/6/schema/enum`.
  Direct contract pointer: `/operation/parameters/6/schema/type`.
  Direct contract pointer: `/operation/x-details`.
- `GET /v1/contacts/{id}/consent-changes` (`listContactConsentChanges`): direct structural and/or referenced schema changes.
  Referenced schemas: `Channel`, `ConsentChange`.
  Direct contract pointer: `/operation/parameters/2/schema/x-details`.
  Direct contract pointer: `/operation/x-details`.
- `GET /v1/contacts/{id}/events` (`listContactEvents`): direct structural and/or referenced schema changes.
  Referenced schemas: `ErrorCode`, `Event`, `EventContext`, `EventContextLibrary`, `EventContextOs`.
  Direct contract pointer: `/operation/parameters/3/schema/x-details`.
  Direct contract pointer: `/operation/parameters/5/schema/x-details`.
- `GET /v1/contacts/{id}/journeys` (`listContactJourneys`): direct structural and/or referenced schema changes.
  Referenced schemas: `JourneyEnrollment`.
  Direct contract pointer: `/operation/parameters/3/schema/x-details`.
  Direct contract pointer: `/operation/x-details`.
- `GET /v1/contacts/{id}/lists` (`listContactLists`): direct structural and/or referenced schema changes.
  Direct contract pointer: `/operation/parameters/2/schema/x-details`.
- `GET /v1/contacts/{id}/messages` (`listContactMessages`): direct structural and/or referenced schema changes.
  Referenced schemas: `Channel`, `ChannelInput`, `ContactMessage`, `MessageBounce`, `MessageCopy`, `OutboundMessage`, `OutboundSms`.
  Direct contract pointer: `/operation/parameters/7/schema/x-details`.
  Direct contract pointer: `/operation/responses/200/content/application~1json/schema/properties/data/items/$ref`.
- `GET /v1/contacts/{id}/segments` (`listContactSegments`): direct structural and/or referenced schema changes.
  Direct contract pointer: `/operation/parameters/3/schema/x-details`.
  Direct contract pointer: `/operation/x-details`.
- `GET /v1/contacts/{id}/topics` (`listContactTopics`): direct structural and/or referenced schema changes.
  Direct contract pointer: `/operation/parameters/0/schema/x-details`.
- `GET /v1/contacts` (`listContacts`): direct structural and/or referenced schema changes.
  Referenced schemas: `ContactConsent`, `ContactDetail`, `ContactPredictedValue`, `ContactPurchaseCycle`, `ContactRecordSource`, `ContactRfm`.
  Direct contract pointer: `/operation/parameters`.
  Direct contract pointer: `/operation/x-details`.
- `GET /v1/conversion-goals` (`listConversionGoals`): direct structural and/or referenced schema changes.
  Referenced schemas: `ConversionGoal`.
- `GET /v1/events/catalog` (`listEventCatalog`): direct structural and/or referenced schema changes.
  Referenced schemas: `EventName`.
  Direct contract pointer: `/operation/parameters/4/schema/enum`.
  Direct contract pointer: `/operation/parameters/4/schema/type`.
  Direct contract pointer: `/operation/x-details`.
- `GET /v1/events` (`listEvents`): direct structural and/or referenced schema changes.
  Referenced schemas: `ErrorCode`, `Event`, `EventContext`, `EventContextLibrary`, `EventContextOs`.
  Direct contract pointer: `/operation/parameters`.
  Direct contract pointer: `/operation/x-details`.
- `GET /v1/forms/{id}/submissions` (`listFormSubmissions`): direct structural and/or referenced schema changes.
  Direct contract pointer: `/operation/parameters`.
- `GET /v1/forms` (`listForms`): direct structural and/or referenced schema changes.
  Referenced schemas: `FormListItem`.
  Direct contract pointer: `/operation/parameters/4/schema/default`.
  Direct contract pointer: `/operation/parameters/4/schema/enum`.
  Direct contract pointer: `/operation/parameters/4/schema/type`.
  Direct contract pointer: `/operation/x-details`.
- `GET /v1/journeys` (`listJourneys`): direct structural and/or referenced schema changes.
  Referenced schemas: `JourneyListItem`, `JourneyTrigger`.
  Direct contract pointer: `/operation/parameters/5/schema/enum`.
  Direct contract pointer: `/operation/parameters/5/schema/type`.
  Direct contract pointer: `/operation/x-details`.
- `GET /v1/lists` (`listLists`): prose/examples only.
- `GET /v1/messages/{id}/deliveries` (`listMessageDeliveries`): direct structural and/or referenced schema changes.
  Direct contract pointer: `/operation/x-details`.
- `GET /v1/messages` (`listMessages`): direct structural and/or referenced schema changes.
  Referenced schemas: `Channel`, `ChannelInput`, `MessageBounce`, `MessageCopy`, `OutboundMessage`, `OutboundSms`.
  Direct contract pointer: `/operation/parameters`.
  Direct contract pointer: `/operation/x-details`.
- `GET /v1/contacts/{id}/installations` (`listPushInstallations`): direct structural and/or referenced schema changes.
  Referenced schemas: `PushInstallation`.
  Direct contract pointer: `/operation/parameters/2/schema/x-details`.
- `GET /v1/push-projects` (`listPushProjects`): direct structural and/or referenced schema changes.
  Referenced schemas: `PushProjectApp`.
  Direct contract pointer: `/operation/x-details`.
- `GET /v1/segments/{id}/contacts` (`listSegmentContacts`): direct structural and/or referenced schema changes.
  Referenced schemas: `ContactConsent`, `ContactDetail`, `ContactPredictedValue`, `ContactPurchaseCycle`, `ContactRecordSource`, `ContactRfm`.
  Direct contract pointer: `/operation/x-details`.
- `GET /v1/segments/{id}/membership-changes` (`listSegmentMembershipChanges`): direct structural and/or referenced schema changes.
  Referenced schemas: `ContactConsent`, `ContactDetail`, `ContactPredictedValue`, `ContactPurchaseCycle`, `ContactRecordSource`, `ContactRfm`.
  Direct contract pointer: `/operation/x-details`.
- `GET /v1/segments` (`listSegments`): direct structural and/or referenced schema changes.
  Referenced schemas: `ActivityCondition`, `AttributeCondition`, `ContactFieldCondition`, `EventCondition`, `InstallationCondition`, `ListCondition`, `Segment`, `TopicCondition`, `VersionComparison`.
  Direct contract pointer: `/operation/x-details`.
- `GET /v1/senders` (`listSenders`): direct structural and/or referenced schema changes.
  Direct contract pointer: `/operation/x-details`.
- `GET /v1/sending-domains` (`listSendingDomains`): direct structural and/or referenced schema changes.
  Referenced schemas: `SendingDomain`, `SendingDomainDnsRecord`.
- `GET /v1/shared-blocks` (`listSharedBlocks`): direct structural and/or referenced schema changes.
  Direct contract pointer: `/operation/x-details`.
- `GET /v1/events/standard-names` (`listStandardEventNames`): direct structural and/or referenced schema changes.
  Direct contract pointer: `/operation/x-details`.
- `GET /v1/suppressions` (`listSuppressions`): direct structural and/or referenced schema changes.
  Referenced schemas: `Suppression`, `SuppressionReason`, `SuppressionReasonInput`.
  Direct contract pointer: `/operation/parameters`.
  Direct contract pointer: `/operation/x-details`.
- `GET /v1/tags` (`listTags`): direct structural and/or referenced schema changes.
  Direct contract pointer: `/operation/x-details`.
- `GET /v1/templates/{id}/versions` (`listTemplateVersions`): prose/examples only.
- `GET /v1/templates` (`listTemplates`): direct structural and/or referenced schema changes.
  Referenced schemas: `TemplateListItem`, `TransactionalDefaults`.
  Direct contract pointer: `/operation/x-details`.
- `GET /v1/topics` (`listTopics`): direct structural and/or referenced schema changes.
  Direct contract pointer: `/operation/x-details`.
- `GET /v1/webhooks/deliveries` (`listWebhookDeliveries`): direct structural and/or referenced schema changes.
  Referenced schemas: `WebhookDelivery`.
  Direct contract pointer: `/operation/parameters/4/schema/enum`.
  Direct contract pointer: `/operation/x-details`.
- `GET /v1/webhooks/events` (`listWebhookEvents`): direct structural and/or referenced schema changes.
  Referenced schemas: `WebhookEventType`.
  Direct contract pointer: `/operation/x-details`.
- `GET /v1/webhooks` (`listWebhooks`): direct structural and/or referenced schema changes.
  Referenced schemas: `Webhook`.
  Direct contract pointer: `/operation/parameters/2/schema/enum`.
- `GET /v1/workspaces` (`listWorkspaces`): direct structural and/or referenced schema changes.
  Referenced schemas: `Workspace`.
- `POST /v1/contacts/{id}/merge` (`mergeContacts`): direct structural and/or referenced schema changes.
  Referenced schemas: `ContactConsent`, `ContactDetail`, `ContactPredictedValue`, `ContactPurchaseCycle`, `ContactRecordSource`, `ContactRfm`.
  Direct contract pointer: `/operation/parameters/0/schema/x-details`.
  Direct contract pointer: `/operation/x-details`.
- `POST /v1/tags/{id}/merge` (`mergeTags`): direct structural and/or referenced schema changes.
  Direct contract pointer: `/operation/x-details`.
- `POST /v1/journeys/{id}/pause` (`pauseJourney`): direct structural and/or referenced schema changes.
  Referenced schemas: `ActivityCondition`, `AttributeCondition`, `BoxedBlock`, `ButtonBlock`, `Columns3Block`, `ColumnsBlock`, `ContactFieldCondition`, `DesignSnapshot`, `DividerBlock`, `EmailBlockStyle`, `EventCondition`, `FooterBlock`, `HeaderBlock`, `HeadingBlock`, `HtmlBlock`, `HtmlSnapshot`, `ImageBlock`, `ImageGroupBlock`, `ImageTextBlock`, `InstallationCondition`, `Journey`, `JourneyStep`, `JourneyTrigger`, `ListBlock`, `ListCondition`, `MenuBlock`, `ProductBlock`, `PushTranslations`, `QuoteBlock`, `RepeatBlock`, `SectionBlock`, `SharedBlockReference`, `SocialBlock`, `SpacerBlock`, `TextBlock`, `TopicCondition`, `VersionComparison`, `VideoBlock`.
  Direct contract pointer: `/operation/x-details`.
- `POST /v1/campaigns/{id}/preview` (`previewCampaign`): direct structural and/or referenced schema changes.
  Direct contract pointer: `/operation/x-details`.
- `POST /v1/segments/preview` (`previewSegment`): direct structural and/or referenced schema changes.
  Referenced schemas: `ActivityConditionInput`, `AttributeConditionInput`, `ContactFieldConditionInput`, `EventConditionInput`, `InstallationConditionInput`, `ListConditionInput`, `SegmentPreviewResult`, `TopicConditionInput`, `VersionComparisonInput`.
  Direct contract pointer: `/operation/x-details`.
- `POST /v1/forms/{id}/publish` (`publishForm`): direct structural and/or referenced schema changes.
  Referenced schemas: `Form`, `FormTheme`.
  Direct contract pointer: `/operation/x-details`.
- `POST /v1/templates/{id}/publish` (`publishTemplate`): direct structural and/or referenced schema changes.
  Referenced schemas: `ActivityCondition`, `AttributeCondition`, `BoxedBlock`, `ButtonBlock`, `Columns3Block`, `ColumnsBlock`, `ContactFieldCondition`, `DesignSnapshot`, `DesignTemplate`, `DividerBlock`, `EmailBlockStyle`, `EventCondition`, `FooterBlock`, `HeaderBlock`, `HeadingBlock`, `HtmlBlock`, `HtmlSnapshot`, `HtmlTemplate`, `ImageBlock`, `ImageGroupBlock`, `ImageTextBlock`, `InstallationCondition`, `ListBlock`, `ListCondition`, `MenuBlock`, `ProductBlock`, `QuoteBlock`, `RepeatBlock`, `SectionBlock`, `SharedBlockReference`, `SocialBlock`, `SpacerBlock`, `TemplateTranslations`, `TextBlock`, `TopicCondition`, `TransactionalDefaults`, `VersionComparison`, `VideoBlock`.
  Direct contract pointer: `/operation/x-details`.
- `POST /v1/webhooks/deliveries/{deliveryId}/redeliver` (`redeliverWebhookDelivery`): direct structural and/or referenced schema changes.
  Referenced schemas: `WebhookDelivery`.
  Direct contract pointer: `/operation/x-details`.
- `POST /v1/contacts/{id}/installations` (`registerPushInstallation`): direct structural and/or referenced schema changes.
  Referenced schemas: `PushInstallation`, `RegisterPushInstallationInput`.
  Direct contract pointer: `/operation/parameters/0/schema/x-details`.
  Direct contract pointer: `/operation/x-details`.
- `POST /v1/templates/{id}/render` (`renderTemplate`): direct structural and/or referenced schema changes.
  Referenced schemas: `RenderTemplateInput`.
  Direct contract pointer: `/operation/x-details`.
- `POST /v1/templates/render` (`renderTemplateContent`): direct structural and/or referenced schema changes.
  Referenced schemas: `ActivityConditionInput`, `AttributeConditionInput`, `BoxedBlockInput`, `ButtonBlockInput`, `Columns3BlockInput`, `ColumnsBlockInput`, `ContactFieldConditionInput`, `DividerBlockInput`, `EmailBlockStyleInput`, `EventConditionInput`, `FooterBlockInput`, `HeaderBlockInput`, `HeadingBlockInput`, `HtmlBlockInput`, `ImageBlockInput`, `ImageGroupBlockInput`, `ImageTextBlockInput`, `InstallationConditionInput`, `ListBlockInput`, `ListConditionInput`, `MenuBlockInput`, `ProductBlockInput`, `QuoteBlockInput`, `RenderDesignContentInput`, `RenderHtmlContentInput`, `RepeatBlockInput`, `SectionBlockInput`, `SharedBlockReferenceInput`, `SocialBlockInput`, `SpacerBlockInput`, `TextBlockInput`, `TopicConditionInput`, `VersionComparisonInput`, `VideoBlockInput`.
  Direct contract pointer: `/operation/x-details`.
- `POST /v1/templates/{id}/versions/{version}/restore` (`restoreTemplateVersion`): direct structural and/or referenced schema changes.
  Referenced schemas: `ActivityCondition`, `AttributeCondition`, `BoxedBlock`, `ButtonBlock`, `Columns3Block`, `ColumnsBlock`, `ContactFieldCondition`, `DesignSnapshot`, `DesignTemplate`, `DividerBlock`, `EmailBlockStyle`, `EventCondition`, `FooterBlock`, `HeaderBlock`, `HeadingBlock`, `HtmlBlock`, `HtmlSnapshot`, `HtmlTemplate`, `ImageBlock`, `ImageGroupBlock`, `ImageTextBlock`, `InstallationCondition`, `ListBlock`, `ListCondition`, `MenuBlock`, `ProductBlock`, `QuoteBlock`, `RepeatBlock`, `SectionBlock`, `SharedBlockReference`, `SocialBlock`, `SpacerBlock`, `TemplateTranslations`, `TextBlock`, `TopicCondition`, `TransactionalDefaults`, `VersionComparison`, `VideoBlock`.
  Direct contract pointer: `/operation/x-details`.
- `POST /v1/workspaces/{externalId}/resume` (`resumeWorkspace`): direct structural and/or referenced schema changes.
  Referenced schemas: `Workspace`.
- `POST /v1/webhooks/{id}/rotate-secret` (`rotateWebhookSecret`): direct structural and/or referenced schema changes.
  Referenced schemas: `CreatedWebhook`.
  Direct contract pointer: `/operation/x-details`.
- `POST /v1/campaigns/{id}/schedule` (`scheduleCampaign`): direct structural and/or referenced schema changes.
  Referenced schemas: `ActivityCondition`, `AttributeCondition`, `BoxedBlock`, `ButtonBlock`, `Campaign`, `CampaignAbTest`, `CampaignContent`, `CampaignDelivery`, `CampaignSchedule`, `Channel`, `Columns3Block`, `ColumnsBlock`, `ContactFieldCondition`, `DividerBlock`, `EmailBlockStyle`, `EmailTranslations`, `EventCondition`, `FooterBlock`, `HeaderBlock`, `HeadingBlock`, `HtmlBlock`, `ImageBlock`, `ImageGroupBlock`, `ImageTextBlock`, `InstallationCondition`, `ListBlock`, `ListCondition`, `MenuBlock`, `ProductBlock`, `PushTranslations`, `QuoteBlock`, `RepeatBlock`, `ScheduleCampaignInput`, `SectionBlock`, `SharedBlockReference`, `SocialBlock`, `SpacerBlock`, `TextBlock`, `TopicCondition`, `VersionComparison`, `VideoBlock`.
  Direct contract pointer: `/operation/x-details`.
- `POST /v1/campaigns/{id}/send` (`sendCampaign`): direct structural and/or referenced schema changes.
  Referenced schemas: `ActivityCondition`, `AttributeCondition`, `BoxedBlock`, `ButtonBlock`, `Campaign`, `CampaignAbTest`, `CampaignContent`, `CampaignDelivery`, `CampaignSchedule`, `Channel`, `Columns3Block`, `ColumnsBlock`, `ContactFieldCondition`, `DividerBlock`, `EmailBlockStyle`, `EmailTranslations`, `EventCondition`, `FooterBlock`, `HeaderBlock`, `HeadingBlock`, `HtmlBlock`, `ImageBlock`, `ImageGroupBlock`, `ImageTextBlock`, `InstallationCondition`, `ListBlock`, `ListCondition`, `MenuBlock`, `ProductBlock`, `PushTranslations`, `QuoteBlock`, `RepeatBlock`, `SectionBlock`, `SharedBlockReference`, `SocialBlock`, `SpacerBlock`, `TextBlock`, `TopicCondition`, `VersionComparison`, `VideoBlock`.
  Direct contract pointer: `/operation/x-details`.
- `POST /v1/templates/test-send` (`sendTemplateTest`): direct structural and/or referenced schema changes.
  Referenced schemas: `ActivityConditionInput`, `AttributeConditionInput`, `BoxedBlockInput`, `ButtonBlockInput`, `Columns3BlockInput`, `ColumnsBlockInput`, `ContactFieldConditionInput`, `DividerBlockInput`, `EmailBlockStyleInput`, `EventConditionInput`, `FooterBlockInput`, `HeaderBlockInput`, `HeadingBlockInput`, `HtmlBlockInput`, `ImageBlockInput`, `ImageGroupBlockInput`, `ImageTextBlockInput`, `InstallationConditionInput`, `ListBlockInput`, `ListConditionInput`, `MenuBlockInput`, `ProductBlockInput`, `QuoteBlockInput`, `RepeatBlockInput`, `SectionBlockInput`, `SendDesignTemplateTestInput`, `SendHtmlTemplateTestInput`, `SharedBlockReferenceInput`, `SocialBlockInput`, `SpacerBlockInput`, `TextBlockInput`, `TopicConditionInput`, `VersionComparisonInput`, `VideoBlockInput`.
  Direct contract pointer: `/operation/x-details`.
- `POST /v1/transactional/messages` (`sendTransactionalMessage`): direct structural and/or referenced schema changes.
  Referenced schemas: `MessageCopy`, `PushTranslationsInput`, `SendTransactionalInput`, `TransactionalMessage`, `TransactionalPushInput`, `TransactionalRecipientInput`, `TransactionalSendResult`, `TransactionalSkippedChannel`, `TransactionalSkippedCopy`, `TransactionalSmsContentInput`.
  Direct contract pointer: `/operation/x-details`.
- `POST /v1/transactional/messages/batch` (`sendTransactionalMessagesBatch`): direct structural and/or referenced schema changes.
  Referenced schemas: `ErrorCode`, `MessageCopy`, `PushTranslationsInput`, `SendTransactionalInput`, `SendTransactionalMessagesBatchResult`, `TransactionalMessage`, `TransactionalPushInput`, `TransactionalRecipientInput`, `TransactionalSkippedChannel`, `TransactionalSkippedCopy`, `TransactionalSmsContentInput`.
  Direct contract pointer: `/operation/x-details`.
- `PUT /v1/contacts/{id}/topics/{topicId}` (`setContactTopic`): direct structural and/or referenced schema changes.
  Referenced schemas: `SetContactTopicInput`.
  Direct contract pointer: `/operation/parameters/0/schema/x-details`.
  Direct contract pointer: `/operation/x-details`.
- `POST /v1/journeys/{id}/simulate` (`simulateJourney`): direct structural and/or referenced schema changes.
  Referenced schemas: `ErrorCode`, `JourneyActivationIssue`, `JourneySimulation`.
  Direct contract pointer: `/operation/x-details`.
- `POST /v1/forms/{id}/submissions` (`submitForm`): direct structural and/or referenced schema changes.
  Direct contract pointer: `/operation/x-details`.
- `POST /v1/workspaces/{externalId}/suspend` (`suspendWorkspace`): direct structural and/or referenced schema changes.
  Referenced schemas: `Workspace`.
  Direct contract pointer: `/operation/x-details`.
- `POST /v1/webhooks/{id}/test` (`testWebhook`): direct structural and/or referenced schema changes.
  Referenced schemas: `DestinationTestResult`, `WebhookDelivery`.
  Direct contract pointer: `/operation/responses/200`.
  Direct contract pointer: `/operation/responses/202`.
  Direct contract pointer: `/operation/x-details`.
- `POST /v1/events/track` (`trackEvent`): direct structural and/or referenced schema changes.
  Referenced schemas: `EventContextInput`, `EventContextLibraryInput`, `EventContextOsInput`, `TrackEventInput`, `TrackedEvent`.
  Direct contract pointer: `/operation/x-details`.
- `POST /v1/events/batch` (`trackEventsBatch`): direct structural and/or referenced schema changes.
  Referenced schemas: `ErrorCode`, `EventContextInput`, `EventContextLibraryInput`, `EventContextOsInput`, `TrackEventInput`, `TrackEventsBatchInput`, `TrackedEvent`.
  Direct contract pointer: `/operation/x-details`.
- `POST /v1/campaigns/{id}/trigger` (`triggerCampaign`): direct structural and/or referenced schema changes.
  Referenced schemas: `ActivityCondition`, `AttributeCondition`, `BoxedBlock`, `ButtonBlock`, `Campaign`, `CampaignAbTest`, `CampaignContent`, `CampaignDelivery`, `CampaignSchedule`, `Channel`, `Columns3Block`, `ColumnsBlock`, `ContactFieldCondition`, `DividerBlock`, `EmailBlockStyle`, `EmailTranslations`, `EventCondition`, `FooterBlock`, `HeaderBlock`, `HeadingBlock`, `HtmlBlock`, `ImageBlock`, `ImageGroupBlock`, `ImageTextBlock`, `InstallationCondition`, `ListBlock`, `ListCondition`, `MenuBlock`, `ProductBlock`, `PushTranslations`, `QuoteBlock`, `RepeatBlock`, `SectionBlock`, `SharedBlockReference`, `SocialBlock`, `SpacerBlock`, `TextBlock`, `TopicCondition`, `VersionComparison`, `VideoBlock`.
  Direct contract pointer: `/operation/x-details`.
- `POST /v1/campaigns/{id}/unarchive` (`unarchiveCampaign`): direct structural and/or referenced schema changes.
  Referenced schemas: `ActivityCondition`, `AttributeCondition`, `BoxedBlock`, `ButtonBlock`, `Campaign`, `CampaignAbTest`, `CampaignContent`, `CampaignDelivery`, `CampaignSchedule`, `Channel`, `Columns3Block`, `ColumnsBlock`, `ContactFieldCondition`, `DividerBlock`, `EmailBlockStyle`, `EmailTranslations`, `EventCondition`, `FooterBlock`, `HeaderBlock`, `HeadingBlock`, `HtmlBlock`, `ImageBlock`, `ImageGroupBlock`, `ImageTextBlock`, `InstallationCondition`, `ListBlock`, `ListCondition`, `MenuBlock`, `ProductBlock`, `PushTranslations`, `QuoteBlock`, `RepeatBlock`, `SectionBlock`, `SharedBlockReference`, `SocialBlock`, `SpacerBlock`, `TextBlock`, `TopicCondition`, `VersionComparison`, `VideoBlock`.
- `POST /v1/forms/{id}/unarchive` (`unarchiveForm`): direct structural and/or referenced schema changes.
  Referenced schemas: `Form`, `FormTheme`.
  Direct contract pointer: `/operation/x-details`.
- `POST /v1/forms/{id}/unpublish` (`unpublishForm`): direct structural and/or referenced schema changes.
  Referenced schemas: `Form`, `FormTheme`.
- `POST /v1/campaigns/{id}/unschedule` (`unscheduleCampaign`): direct structural and/or referenced schema changes.
  Referenced schemas: `ActivityCondition`, `AttributeCondition`, `BoxedBlock`, `ButtonBlock`, `Campaign`, `CampaignAbTest`, `CampaignContent`, `CampaignDelivery`, `CampaignSchedule`, `Channel`, `Columns3Block`, `ColumnsBlock`, `ContactFieldCondition`, `DividerBlock`, `EmailBlockStyle`, `EmailTranslations`, `EventCondition`, `FooterBlock`, `HeaderBlock`, `HeadingBlock`, `HtmlBlock`, `ImageBlock`, `ImageGroupBlock`, `ImageTextBlock`, `InstallationCondition`, `ListBlock`, `ListCondition`, `MenuBlock`, `ProductBlock`, `PushTranslations`, `QuoteBlock`, `RepeatBlock`, `SectionBlock`, `SharedBlockReference`, `SocialBlock`, `SpacerBlock`, `TextBlock`, `TopicCondition`, `VersionComparison`, `VideoBlock`.
  Direct contract pointer: `/operation/x-details`.
- `PATCH /v1/assets/{id}` (`updateAsset`): direct structural and/or referenced schema changes.
  Referenced schemas: `Asset`.
- `PATCH /v1/campaigns/{id}` (`updateCampaign`): direct structural and/or referenced schema changes.
  Referenced schemas: `AbTestSettingsInput`, `ActivityCondition`, `ActivityConditionInput`, `AttributeCondition`, `AttributeConditionInput`, `BoxedBlock`, `BoxedBlockInput`, `ButtonBlock`, `ButtonBlockInput`, `Campaign`, `CampaignAbTest`, `CampaignContent`, `CampaignDelivery`, `CampaignDeliveryInput`, `CampaignSchedule`, `Channel`, `ChannelInput`, `Columns3Block`, `Columns3BlockInput`, `ColumnsBlock`, `ColumnsBlockInput`, `ContactFieldCondition`, `ContactFieldConditionInput`, `DesignSnapshotInput`, `DividerBlock`, `DividerBlockInput`, `EmailBlockStyle`, `EmailBlockStyleInput`, `EmailTranslations`, `EventCondition`, `EventConditionInput`, `FooterBlock`, `FooterBlockInput`, `HeaderBlock`, `HeaderBlockInput`, `HeadingBlock`, `HeadingBlockInput`, `HtmlBlock`, `HtmlBlockInput`, `HtmlSnapshotInput`, `ImageBlock`, `ImageBlockInput`, `ImageGroupBlock`, `ImageGroupBlockInput`, `ImageTextBlock`, `ImageTextBlockInput`, `InstallationCondition`, `InstallationConditionInput`, `ListBlock`, `ListBlockInput`, `ListCondition`, `ListConditionInput`, `MenuBlock`, `MenuBlockInput`, `ProductBlock`, `ProductBlockInput`, `PushTranslations`, `PushTranslationsInput`, `QuoteBlock`, `QuoteBlockInput`, `RepeatBlock`, `RepeatBlockInput`, `SectionBlock`, `SectionBlockInput`, `SharedBlockReference`, `SharedBlockReferenceInput`, `SocialBlock`, `SocialBlockInput`, `SpacerBlock`, `SpacerBlockInput`, `TextBlock`, `TextBlockInput`, `TopicCondition`, `TopicConditionInput`, `UpdateCampaignInput`, `VersionComparison`, `VersionComparisonInput`, `VideoBlock`, `VideoBlockInput`.
  Direct contract pointer: `/operation/x-details`.
- `PATCH /v1/contacts/{id}` (`updateContact`): direct structural and/or referenced schema changes.
  Referenced schemas: `ContactConsent`, `ContactDetail`, `ContactPredictedValue`, `ContactPurchaseCycle`, `ContactRecordSource`, `ContactRfm`, `SetContactConsentInput`, `UpdateContactInput`.
  Direct contract pointer: `/operation/parameters/0/schema/x-details`.
  Direct contract pointer: `/operation/x-details`.
- `PATCH /v1/conversion-goals/{id}` (`updateConversionGoal`): direct structural and/or referenced schema changes.
  Referenced schemas: `ConversionGoal`.
  Direct contract pointer: `/operation/x-details`.
- `PATCH /v1/forms/{id}` (`updateForm`): direct structural and/or referenced schema changes.
  Referenced schemas: `Form`, `FormFieldInput`, `FormTheme`, `FormThemeInput`, `UpdateFormInput`.
  Direct contract pointer: `/operation/x-details`.
- `PATCH /v1/journeys/{id}` (`updateJourney`): direct structural and/or referenced schema changes.
  Referenced schemas: `ActivityCondition`, `ActivityConditionInput`, `AttributeCondition`, `AttributeConditionInput`, `BoxedBlock`, `BoxedBlockInput`, `ButtonBlock`, `ButtonBlockInput`, `Columns3Block`, `Columns3BlockInput`, `ColumnsBlock`, `ColumnsBlockInput`, `ContactFieldCondition`, `ContactFieldConditionInput`, `DesignSnapshot`, `DesignSnapshotInput`, `DividerBlock`, `DividerBlockInput`, `EmailBlockStyle`, `EmailBlockStyleInput`, `EventCondition`, `EventConditionInput`, `FooterBlock`, `FooterBlockInput`, `HeaderBlock`, `HeaderBlockInput`, `HeadingBlock`, `HeadingBlockInput`, `HtmlBlock`, `HtmlBlockInput`, `HtmlSnapshot`, `HtmlSnapshotInput`, `ImageBlock`, `ImageBlockInput`, `ImageGroupBlock`, `ImageGroupBlockInput`, `ImageTextBlock`, `ImageTextBlockInput`, `InstallationCondition`, `InstallationConditionInput`, `Journey`, `JourneyStep`, `JourneyTrigger`, `JourneyTriggerInput`, `ListBlock`, `ListBlockInput`, `ListCondition`, `ListConditionInput`, `MenuBlock`, `MenuBlockInput`, `ProductBlock`, `ProductBlockInput`, `PushTranslations`, `PushTranslationsInput`, `QuoteBlock`, `QuoteBlockInput`, `RepeatBlock`, `RepeatBlockInput`, `SectionBlock`, `SectionBlockInput`, `SharedBlockReference`, `SharedBlockReferenceInput`, `SocialBlock`, `SocialBlockInput`, `SpacerBlock`, `SpacerBlockInput`, `TextBlock`, `TextBlockInput`, `TopicCondition`, `TopicConditionInput`, `UpdateJourneyInput`, `VersionComparison`, `VersionComparisonInput`, `VideoBlock`, `VideoBlockInput`.
  Direct contract pointer: `/operation/x-details`.
- `PATCH /v1/lists/{id}` (`updateList`): prose/examples only.
- `PATCH /v1/segments/{id}` (`updateSegment`): direct structural and/or referenced schema changes.
  Referenced schemas: `ActivityCondition`, `ActivityConditionInput`, `AttributeCondition`, `AttributeConditionInput`, `ContactFieldCondition`, `ContactFieldConditionInput`, `EventCondition`, `EventConditionInput`, `InstallationCondition`, `InstallationConditionInput`, `ListCondition`, `ListConditionInput`, `Segment`, `TopicCondition`, `TopicConditionInput`, `VersionComparison`, `VersionComparisonInput`.
  Direct contract pointer: `/operation/x-details`.
- `PATCH /v1/shared-blocks/{id}` (`updateSharedBlock`): direct structural and/or referenced schema changes.
  Referenced schemas: `ActivityCondition`, `ActivityConditionInput`, `AttributeCondition`, `AttributeConditionInput`, `BoxedBlock`, `BoxedBlockInput`, `ButtonBlock`, `ButtonBlockInput`, `Columns3Block`, `Columns3BlockInput`, `ColumnsBlock`, `ColumnsBlockInput`, `ContactFieldCondition`, `ContactFieldConditionInput`, `DividerBlock`, `DividerBlockInput`, `EmailBlockStyle`, `EmailBlockStyleInput`, `EventCondition`, `EventConditionInput`, `FooterBlock`, `FooterBlockInput`, `HeaderBlock`, `HeaderBlockInput`, `HeadingBlock`, `HeadingBlockInput`, `HtmlBlock`, `HtmlBlockInput`, `ImageBlock`, `ImageBlockInput`, `ImageGroupBlock`, `ImageGroupBlockInput`, `ImageTextBlock`, `ImageTextBlockInput`, `InstallationCondition`, `InstallationConditionInput`, `ListBlock`, `ListBlockInput`, `ListCondition`, `ListConditionInput`, `MenuBlock`, `MenuBlockInput`, `ProductBlock`, `ProductBlockInput`, `QuoteBlock`, `QuoteBlockInput`, `RepeatBlock`, `RepeatBlockInput`, `SectionBlock`, `SectionBlockInput`, `SharedBlock`, `SharedBlockReference`, `SharedBlockReferenceInput`, `SocialBlock`, `SocialBlockInput`, `SpacerBlock`, `SpacerBlockInput`, `TextBlock`, `TextBlockInput`, `TopicCondition`, `TopicConditionInput`, `UpdateSharedBlockInput`, `VersionComparison`, `VersionComparisonInput`, `VideoBlock`, `VideoBlockInput`.
  Direct contract pointer: `/operation/x-details`.
- `PATCH /v1/tags/{id}` (`updateTag`): prose/examples only.
- `PATCH /v1/templates/{id}` (`updateTemplate`): direct structural and/or referenced schema changes.
  Referenced schemas: `ActivityCondition`, `ActivityConditionInput`, `AttributeCondition`, `AttributeConditionInput`, `BoxedBlock`, `BoxedBlockInput`, `ButtonBlock`, `ButtonBlockInput`, `Columns3Block`, `Columns3BlockInput`, `ColumnsBlock`, `ColumnsBlockInput`, `ContactFieldCondition`, `ContactFieldConditionInput`, `DesignSnapshot`, `DesignSnapshotInput`, `DesignTemplate`, `DividerBlock`, `DividerBlockInput`, `EmailBlockStyle`, `EmailBlockStyleInput`, `EventCondition`, `EventConditionInput`, `FooterBlock`, `FooterBlockInput`, `HeaderBlock`, `HeaderBlockInput`, `HeadingBlock`, `HeadingBlockInput`, `HtmlBlock`, `HtmlBlockInput`, `HtmlSnapshot`, `HtmlSnapshotInput`, `HtmlTemplate`, `ImageBlock`, `ImageBlockInput`, `ImageGroupBlock`, `ImageGroupBlockInput`, `ImageTextBlock`, `ImageTextBlockInput`, `InstallationCondition`, `InstallationConditionInput`, `ListBlock`, `ListBlockInput`, `ListCondition`, `ListConditionInput`, `MenuBlock`, `MenuBlockInput`, `ProductBlock`, `ProductBlockInput`, `QuoteBlock`, `QuoteBlockInput`, `RepeatBlock`, `RepeatBlockInput`, `SectionBlock`, `SectionBlockInput`, `SharedBlockReference`, `SharedBlockReferenceInput`, `SocialBlock`, `SocialBlockInput`, `SpacerBlock`, `SpacerBlockInput`, `TemplateTranslations`, `TextBlock`, `TextBlockInput`, `TopicCondition`, `TopicConditionInput`, `TransactionalDefaults`, `UpdateTemplateInput`, `VersionComparison`, `VersionComparisonInput`, `VideoBlock`, `VideoBlockInput`.
  Direct contract pointer: `/operation/x-details`.
- `PATCH /v1/topics/{id}` (`updateTopic`): prose/examples only.
- `PATCH /v1/webhooks/{id}` (`updateWebhook`): direct structural and/or referenced schema changes.
  Referenced schemas: `UpdateWebhookInput`, `Webhook`.
  Direct contract pointer: `/operation/x-details`.
- `PATCH /v1/workspaces/{externalId}` (`updateWorkspace`): direct structural and/or referenced schema changes.
  Referenced schemas: `UpdateWorkspaceInput`, `Workspace`.
- `POST /v1/assets` (`uploadAsset`): direct structural and/or referenced schema changes.
  Referenced schemas: `Asset`.
  Direct contract pointer: `/operation/x-details`.

## Schema-level changes

334 → 372 components; 38 added, 0 removed, 200 structurally modified, 7 modified only in prose/examples. Exact before/after values are in comparison.json.

- Added `BreakdownInput`.
- Added `CampaignSmsMessageCounts`.
- Added `ContactMessage`.
- Added `ContactPredictedValue`.
- Added `ContactPurchaseCycle`.
- Added `ContactRecordSource`.
- Added `ConversionGoalTotals`.
- Added `ConvertedRevenue`.
- Added `DestinationTestResult`.
- Added `EmailLanguageCounts`.
- Added `EmailTranslations`.
- Added `EventContextLibrary`.
- Added `EventContextLibraryInput`.
- Added `EventContextOs`.
- Added `EventContextOsInput`.
- Added `JourneySmsCounts`.
- Added `MessageBounce`.
- Added `MessageCopy`.
- Added `MessageSmsContent`.
- Added `OutboundSms`.
- Added `OverviewSmsCounts`.
- Added `PushTranslations`.
- Added `PushTranslationsInput`.
- Added `SmsBlocker`.
- Added `SmsCampaignEstimate`.
- Added `SmsConnection`.
- Added `SmsEligibility`.
- Added `SmsProviderBalance`.
- Added `SmsSender`.
- Added `SmsSenderGroup`.
- Added `TemplateTranslations`.
- Added `TransactionalChannelTotals`.
- Added `TransactionalMessagePerformance`.
- Added `TransactionalSkippedCopy`.
- Added `TransactionalSmsContentInput`.
- Added `TransactionalSmsCounts`.
- Added `VersionComparison`.
- Added `VersionComparisonInput`.

### AbTestSettingsInput

- `/properties/decideAfter/x-details` (added).
- `/properties/versions/items/properties/email/x-details` (added).
- `/properties/winnerBy/x-details` (added).

### AbTestVersionResult

- `/properties/clickUntracked` (added).
- `/properties/openUntracked` (added).
- `/required` (changed).

### ActivateJourneyInput

- `/properties/enrollCurrentMembers/x-details` (added).

### ActivityCondition

- `/properties/activity/enum` (changed).
- `/properties/activity/x-details` (added).
- `/properties/channel/enum` (changed).
- `/properties/within` (added).
- `/properties/withinDays` (removed).

### ActivityConditionInput

- `/properties/activity/enum` (changed).
- `/properties/activity/x-details` (added).
- `/properties/channel/enum` (changed).
- `/properties/within` (added).
- `/properties/withinDays` (removed).

### AddSuppressionsInput

- `/anyOf` (added).
- `/properties/phones` (added).
- `/required` (removed).

### ApiCaller

- `/properties/apiKey/properties/scopes/items/enum` (changed).
- `/properties/apiKey/properties/source/anyOf/0/enum` (changed).

### Asset

- `/properties/type/x-details` (added).

### AssetUsage

- `/properties/campaigns/items/properties/locked/x-details` (added).
- `/properties/journeys/items/properties/locked/x-details` (added).
- `/properties/journeysWithEnrollments/items/properties/locked/x-details` (added).
- `/properties/journeysWithEnrollments/x-details` (added).
- `/properties/messages/items/properties/locked/x-details` (added).
- `/properties/messages/x-details` (added).
- `/properties/sharedBlocks/items/properties/locked/x-details` (added).
- `/properties/templates/items/properties/locked/x-details` (added).

### AttributeCondition

- `/properties/operator/x-details` (added).
- `/properties/value/x-details` (added).

### AttributeConditionInput

- `/properties/operator/x-details` (added).
- `/properties/value/x-details` (added).

### BoxedBlock

- `/properties/showOn/x-details` (added).
- `/properties/visibleIfPresent/x-details` (added).

### BoxedBlockInput

- `/properties/showOn/x-details` (added).
- `/properties/visibleIfPresent/x-details` (added).

### ButtonBlock

- `/properties/href/x-details` (added).
- `/properties/showOn/x-details` (added).
- `/properties/visibleIfPresent/x-details` (added).

### ButtonBlockInput

- `/properties/href/x-details` (added).
- `/properties/showOn/x-details` (added).
- `/properties/visibleIfPresent/x-details` (added).

### Campaign

- `/properties/audienceName/x-details` (added).
- `/properties/pendingAgentReview/x-details` (added).
- `/properties/schedule/x-details` (added).
- `/properties/sendApprovalRequest/x-details` (added).
- `/properties/status/x-details` (added).

### CampaignAbTest

- `/properties/decideAfter/x-details` (added).
- `/properties/versions/items/properties/email/properties/templateSnapshot/oneOf/0/properties/blocks/x-details` (added).
- `/properties/versions/items/properties/email/properties/translations` (added).
- `/properties/winnerBy/x-details` (added).

### CampaignBlocker

- `/properties/code/enum` (changed).

### CampaignBreakdown

- `/properties/groupBy/enum` (changed).
- `/properties/groupBy/x-details` (added).
- `/properties/other/anyOf/0/properties/clickUntracked` (added).
- `/properties/other/anyOf/0/properties/openUntracked` (added).
- `/properties/other/anyOf/0/required` (changed).
- `/properties/rows/items/properties/clickUntracked` (added).
- `/properties/rows/items/properties/key/x-details` (added).
- `/properties/rows/items/properties/openUntracked` (added).
- `/properties/rows/items/required` (changed).

### CampaignContent

- `/properties/email/properties/templateSnapshot/oneOf/0/properties/blocks/x-details` (added).
- `/properties/email/properties/translations` (added).
- `/properties/push/properties/overrides/properties/android/properties/channelId/x-details` (added).
- `/properties/push/properties/overrides/properties/android/properties/urgency/x-details` (added).
- `/properties/push/properties/overrides/properties/ios/properties/urgency/x-details` (added).
- `/properties/push/properties/overrides/properties/web/properties/urgency/x-details` (added).
- `/properties/push/properties/overrides/x-details` (added).
- `/properties/push/properties/translations` (added).
- `/properties/push/properties/urgency/x-details` (added).
- `/properties/sms` (added).

### CampaignDelivery

- `/properties/expiresAfter/x-details` (added).
- `/properties/rateLimit/x-details` (added).

### CampaignDeliveryInput

- `/properties/expiresAfter/x-details` (added).
- `/properties/rateLimit/x-details` (added).

### CampaignEligibility

- `/properties/abTestSplit/anyOf/0/properties/expectedPerVersion/x-details` (added).
- `/properties/abTestSplit/x-details` (added).
- `/properties/abTestWarnings/x-details` (added).
- `/properties/blockers/x-details` (added).
- `/properties/channels/items/oneOf` (changed).
- `/properties/contentWarnings/x-details` (added).

### CampaignLink

- `/properties/positions` (added).
- `/required` (changed).

### CampaignListItem

- `/properties/audienceName/x-details` (added).
- `/properties/pendingAgentReview/x-details` (added).
- `/properties/schedule/x-details` (added).
- `/properties/sendApprovalRequest/x-details` (added).
- `/properties/status/x-details` (added).

### CampaignMessageCounts

- `/properties/byStatus/x-details` (added).
- `/properties/clickUntracked` (added).
- `/properties/clickedByMachine/x-details` (added).
- `/properties/openUntracked` (added).
- `/properties/openedByMachine/x-details` (added).
- `/properties/simulated/x-details` (added).
- `/required` (changed).

### CampaignMetrics

- `/properties/abTest/anyOf/0/properties/versions/x-details` (added).
- `/properties/convertedRevenue` (added).
- `/properties/deliverabilityHealth/x-details` (added).
- `/properties/emailByLanguage` (added).
- `/properties/revenueWithheld/x-details` (added).
- `/properties/sms` (added).
- `/required` (changed).

### CampaignPerformance

- `/properties/convertedRevenue` (added).
- `/properties/email/properties/clickUntracked` (added).
- `/properties/email/properties/openUntracked` (added).
- `/properties/email/properties/openedByMachine/x-details` (added).
- `/properties/email/properties/rates/additionalProperties` (added).
- `/properties/email/properties/rates/properties` (added).
- `/properties/email/properties/rates/required` (added).
- `/properties/email/properties/rates/type` (added).
- `/properties/email/properties/rates/x-details` (added).
- `/properties/email/properties/simulated` (added).
- `/properties/email/required` (changed).
- `/properties/firstAttemptedAt/x-details` (added).
- `/properties/revenueWithheld/x-details` (added).
- `/properties/sms` (added).
- `/required` (changed).

### CampaignPushMessageCounts

- `/properties/devices/properties/byPlatform/properties/android/properties/delivered` (added).
- `/properties/devices/properties/byPlatform/properties/android/properties/directOpens` (added).
- `/properties/devices/properties/byPlatform/properties/android/properties/influencedOpens` (added).
- `/properties/devices/properties/byPlatform/properties/android/required` (changed).
- `/properties/devices/properties/byPlatform/properties/ios/properties/delivered` (added).
- `/properties/devices/properties/byPlatform/properties/ios/properties/directOpens` (added).
- `/properties/devices/properties/byPlatform/properties/ios/properties/influencedOpens` (added).
- `/properties/devices/properties/byPlatform/properties/ios/required` (changed).
- `/properties/devices/properties/byPlatform/properties/web/properties/delivered` (added).
- `/properties/devices/properties/byPlatform/properties/web/properties/directOpens` (added).
- `/properties/devices/properties/byPlatform/properties/web/properties/influencedOpens` (added).
- `/properties/devices/properties/byPlatform/properties/web/required` (changed).
- `/properties/devices/properties/delivered` (added).
- `/properties/devices/properties/directOpens` (added).
- `/properties/devices/properties/influencedOpens` (added).
- `/properties/devices/required` (changed).
- `/properties/devices/x-details` (added).

### CampaignSchedule

- `/oneOf/1/properties/ifTimeHasPassed/x-details` (added).
- `/oneOf/1/properties/localDateTime/x-details` (added).

### CampaignSeries

- `/properties/points/items/properties/sms` (added).

### Channel

- `/enum` (changed).

### ChannelInput

- `/enum` (changed).

### Columns3Block

- `/properties/showOn/x-details` (added).
- `/properties/visibleIfPresent/x-details` (added).
- `/properties/widths/x-details` (added).

### Columns3BlockInput

- `/properties/showOn/x-details` (added).
- `/properties/visibleIfPresent/x-details` (added).
- `/properties/widths/x-details` (added).

### ColumnsBlock

- `/properties/showOn/x-details` (added).
- `/properties/visibleIfPresent/x-details` (added).
- `/properties/widths/x-details` (added).

### ColumnsBlockInput

- `/properties/showOn/x-details` (added).
- `/properties/visibleIfPresent/x-details` (added).
- `/properties/widths/x-details` (added).

### ConsentChange

- `/properties/source/enum` (changed).

### Contact

- `/properties/predictedValue` (added).
- `/properties/purchaseCycle` (added).
- `/properties/rfm/x-details` (added).
- `/required` (changed).

### ContactConsent

- `/properties/sms` (added).
- `/required` (changed).

### ContactDataExport

- `/properties/consentChanges/items/properties/source/enum` (changed).
- `/properties/messages/items/properties/recipientPhone` (added).
- `/properties/messages/items/properties/repliedAt` (added).
- `/properties/messages/items/required` (changed).
- `/properties/pushDevices/items/properties/kind/enum` (changed).

### ContactDetail

- `/properties/emailSuppression/properties/reason/x-details` (added).
- `/properties/predictedValue` (added).
- `/properties/purchaseCycle` (added).
- `/properties/recordSource` (added).
- `/properties/rfm/x-details` (added).
- `/required` (changed).

### ContactFieldCondition

- `/properties/field/enum` (changed).
- `/properties/field/x-details` (added).
- `/properties/operator/x-details` (added).
- `/properties/value/x-details` (added).

### ContactFieldConditionInput

- `/properties/field/enum` (changed).
- `/properties/field/x-details` (added).
- `/properties/operator/x-details` (added).
- `/properties/value/x-details` (added).

### ContactRfm

- `/properties/totalSpent/x-details` (added).

### ConversionGoal

- `/properties/countedFrom/x-details` (added).
- `/properties/windowChangedAt/x-details` (added).

### ConversionGoalMetrics

- `/properties/conversionsWithoutValue/x-details` (added).
- `/properties/reachedContacts/x-details` (added).

### CreateCampaignInput

- `/properties/abTest/x-details` (added).
- `/properties/content/properties/email/properties/translations` (added).
- `/properties/content/properties/push/properties/overrides/properties/android/properties/channelId/x-details` (added).
- `/properties/content/properties/push/properties/overrides/properties/android/properties/urgency/x-details` (added).
- `/properties/content/properties/push/properties/overrides/properties/ios/properties/urgency/x-details` (added).
- `/properties/content/properties/push/properties/overrides/properties/web/properties/urgency/x-details` (added).
- `/properties/content/properties/push/properties/overrides/x-details` (added).
- `/properties/content/properties/push/properties/translations` (added).
- `/properties/content/properties/push/properties/urgency/x-details` (added).
- `/properties/content/properties/sms` (added).
- `/properties/exclusions/x-details` (added).

### CreateConversionGoalInput

- `/properties/currency/x-details` (added).
- `/properties/occurrence/x-details` (added).

### CreateDesignTemplateInput

- `/properties/blocks/x-details` (added).
- `/properties/transactionalDefaults/x-details` (added).
- `/properties/translations` (added).

### CreateFormInput

- `/properties/captcha/x-details` (added).
- `/properties/consent/properties/sms` (added).
- `/properties/hiddenFields/x-details` (added).
- `/properties/location/x-details` (added).
- `/properties/notifyUserIds/x-details` (added).
- `/properties/share/x-details` (added).
- `/properties/slug/x-details` (added).

### CreateHtmlTemplateInput

- `/properties/html/x-details` (added).
- `/properties/transactionalDefaults/x-details` (added).
- `/properties/translations` (added).

### CreateJourneyInput

- `/properties/exitConditions/items/oneOf/0/properties/includeEarlierEvents` (added).
- `/properties/exitConditions/items/oneOf/0/properties/matchTriggerProperty` (added).
- `/properties/maxEntries/x-details` (added).
- `/properties/minHoursBetweenSends` (added).
- `/properties/steps/items/oneOf/0/properties/businessDays/x-details` (added).
- `/properties/steps/items/oneOf/0/properties/id/x-details` (added).
- `/properties/steps/items/oneOf/0/properties/nextStep/x-details` (added).
- `/properties/steps/items/oneOf/0/properties/until/properties/offset/x-details` (added).
- `/properties/steps/items/oneOf/1/properties/id/x-details` (added).
- `/properties/steps/items/oneOf/2/properties/id/x-details` (added).
- `/properties/steps/items/oneOf/2/properties/nextStep/x-details` (added).
- `/properties/steps/items/oneOf/3/oneOf` (changed).
- `/properties/steps/items/oneOf/4/properties/id/x-details` (added).
- `/properties/steps/items/oneOf/5/properties/id/x-details` (added).
- `/properties/steps/items/oneOf/6/properties/id/x-details` (added).
- `/properties/steps/items/oneOf/7/properties/id/x-details` (added).
- `/properties/steps/items/oneOf/7/properties/paths/description` (changed).
- `/properties/steps/items/oneOf/7/properties/paths/x-details` (added).
- `/properties/steps/items/oneOf/8/properties/id/x-details` (added).
- `/properties/steps/items/oneOf/8/properties/nextStep/x-details` (added).
- `/properties/steps/x-details` (added).

### CreateSharedBlockInput

- `/properties/blocks/x-details` (added).

### CreateWebhookInput

- `/properties/events/items/enum` (changed).
- `/properties/events/maxItems` (changed).
- `/properties/name` (added).
- `/properties/source/enum` (changed).

### CreateWorkspaceInput

- `/properties/contactOptIn` (added).
- `/properties/currency` (added).
- `/properties/mailKind` (added).
- `/properties/website` (added).

### CreatedWebhook

- `/properties/destinationId` (added).
- `/properties/events/items/enum` (changed).
- `/properties/name` (added).
- `/properties/source/anyOf/0/enum` (changed).
- `/required` (changed).

### DeleteSuppressionsInput

- `/anyOf` (added).
- `/properties/phones` (added).
- `/required` (removed).

### DeliverabilityHealth

- `/x-details` (added).

### DeliverabilityLimits

- `/x-details` (added).

### DesignSnapshot

- `/properties/blocks/x-details` (added).

### DesignSnapshotInput

- `/properties/blocks/x-details` (added).

### DesignTemplate

- `/properties/blocks/x-details` (added).
- `/properties/hasUnpublishedChanges/x-details` (added).
- `/properties/thumbnailUrl/x-details` (added).
- `/properties/translations` (added).
- `/required` (changed).

### DesignTemplateVersion

- `/properties/blocks/x-details` (added).
- `/properties/brandKit/x-details` (added).
- `/properties/translations` (added).
- `/required` (changed).

### DividerBlock

- `/properties/showOn/x-details` (added).
- `/properties/visibleIfPresent/x-details` (added).

### DividerBlockInput

- `/properties/showOn/x-details` (added).
- `/properties/visibleIfPresent/x-details` (added).

### EmailBlockStyle

- `/properties/fontFamily/x-details` (added).
- `/properties/mobilePadding/x-details` (added).

### EmailBlockStyleInput

- `/properties/fontFamily/x-details` (added).
- `/properties/mobilePadding/x-details` (added).

### EmailBlocker

- `/properties/code/enum` (changed).

### EmailEligibility

- `/properties/mergeTagSkipped/x-details` (added).

### EndedJourney

- `/properties/exitConditions/items/oneOf/0/properties/includeEarlierEvents` (added).
- `/properties/exitConditions/items/oneOf/0/properties/matchTriggerProperty` (added).
- `/properties/maxEntries/x-details` (added).
- `/properties/minHoursBetweenSends` (added).
- `/properties/pendingAgentReview/x-details` (added).
- `/properties/steps/x-details` (added).
- `/required` (changed).

### ErrorCode

- `/enum` (changed).
- `/x-errors/INTEGRATION_PAUSED` (added).
- `/x-errors/RECIPIENT_PHONE_MISSING` (added).
- `/x-errors/SENDING_REVIEW_REQUIRED` (added).
- `/x-errors/SMS_CONNECTION_INVALID` (added).
- `/x-errors/SMS_INSUFFICIENT_FUNDS` (added).
- `/x-errors/SMS_NOT_CONNECTED` (added).
- `/x-errors/SMS_OPT_OUT_MISSING` (added).
- `/x-errors/SMS_SENDER_UNAVAILABLE` (added).
- `/x-errors/SOURCE_DISABLED` (added).

### Event

- `/oneOf/0/properties/expiresAt/x-details` (added).
- `/oneOf/0/properties/source/enum` (changed).
- `/oneOf/0/properties/source/x-details` (added).
- `/oneOf/0/properties/sourceId` (added).
- `/oneOf/0/required` (changed).
- `/oneOf/1/properties/source/enum` (changed).
- `/oneOf/1/properties/source/x-details` (added).
- `/oneOf/1/properties/sourceId` (added).
- `/oneOf/1/required` (changed).

### EventCondition

- `/properties/where/items/properties/operator/x-details` (added).
- `/properties/where/items/properties/value/x-details` (added).
- `/properties/within` (added).
- `/properties/withinDays` (removed).

### EventConditionInput

- `/properties/where/items/properties/operator/x-details` (added).
- `/properties/where/items/properties/value/x-details` (added).
- `/properties/within` (added).
- `/properties/withinDays` (removed).

### EventContext

- `/properties/app` (added).
- `/properties/campaign/properties/content/maxLength` (removed).
- `/properties/campaign/properties/medium/maxLength` (removed).
- `/properties/campaign/properties/name/maxLength` (removed).
- `/properties/campaign/properties/source/maxLength` (removed).
- `/properties/campaign/properties/term/maxLength` (removed).
- `/properties/device/properties/manufacturer` (added).
- `/properties/device/properties/type` (added).
- `/properties/library/$ref` (added).
- `/properties/library/additionalProperties` (removed).
- `/properties/library/properties` (removed).
- `/properties/library/type` (removed).
- `/properties/os` (added).
- `/properties/page/properties/path/maxLength` (removed).
- `/properties/page/properties/referrer/maxLength` (removed).
- `/properties/page/properties/search` (added).
- `/properties/page/properties/title/maxLength` (removed).
- `/properties/page/properties/url/maxLength` (removed).
- `/properties/page/x-details` (added).
- `/properties/screen` (added).

### EventContextInput

- `/properties/app` (added).
- `/properties/campaign/properties/content/maxLength` (removed).
- `/properties/campaign/properties/medium/maxLength` (removed).
- `/properties/campaign/properties/name/maxLength` (removed).
- `/properties/campaign/properties/source/maxLength` (removed).
- `/properties/campaign/properties/term/maxLength` (removed).
- `/properties/device/properties/manufacturer` (added).
- `/properties/device/properties/type` (added).
- `/properties/library/$ref` (added).
- `/properties/library/additionalProperties` (removed).
- `/properties/library/properties` (removed).
- `/properties/library/type` (removed).
- `/properties/locale/maxLength` (removed).
- `/properties/os` (added).
- `/properties/page/properties/path/maxLength` (removed).
- `/properties/page/properties/referrer/maxLength` (removed).
- `/properties/page/properties/search` (added).
- `/properties/page/properties/title/maxLength` (removed).
- `/properties/page/properties/url/maxLength` (removed).
- `/properties/page/x-details` (added).
- `/properties/screen` (added).

### EventName

- `/properties/recorded/x-details` (added).

### EventSummary

- `/properties/sample/properties/properties/items/properties/types/x-details` (added).
- `/properties/usedBy/x-details` (added).

### FooterBlock

- `/properties/unsubscribeLabel/x-details` (added).
- `/properties/unsubscribeLink/x-details` (added).

### FooterBlockInput

- `/properties/unsubscribeLabel/x-details` (added).
- `/properties/unsubscribeLink/x-details` (added).

### Form

- `/properties/consent/properties/sms` (added).
- `/properties/hiddenFields/x-details` (added).
- `/properties/location/x-details` (added).
- `/properties/slug/x-details` (added).

### FormFieldInput

- `/properties/key/x-details` (added).
- `/properties/options/x-details` (added).

### FormListItem

- `/properties/location/x-details` (added).
- `/properties/slug/x-details` (added).

### FormTheme

- `/properties/fontFamily/x-details` (added).
- `/properties/inputs/properties/width/x-details` (added).

### FormThemeInput

- `/properties/fontFamily/x-details` (added).
- `/properties/inputs/properties/width/x-details` (added).

### FunnelDefinitionInput

- `/properties/breakdown` (added).
- `/properties/breakdownLimit` (added).
- `/properties/conversionWindow` (added).
- `/properties/from/x-details` (added).
- `/properties/to/x-details` (added).
- `/properties/withinDays` (removed).

### FunnelReport

- `/properties/breakdown` (added).
- `/properties/conversionWindow` (added).
- `/properties/withinDays` (removed).
- `/required` (changed).

### HeaderBlock

- `/properties/alt/x-details` (added).
- `/properties/href/x-details` (added).
- `/properties/showOn/x-details` (added).
- `/properties/visibleIfPresent/x-details` (added).
- `/properties/width/x-details` (added).

### HeaderBlockInput

- `/properties/alt/x-details` (added).
- `/properties/href/x-details` (added).
- `/properties/showOn/x-details` (added).
- `/properties/visibleIfPresent/x-details` (added).
- `/properties/width/x-details` (added).

### HeadingBlock

- `/properties/showOn/x-details` (added).
- `/properties/visibleIfPresent/x-details` (added).

### HeadingBlockInput

- `/properties/showOn/x-details` (added).
- `/properties/visibleIfPresent/x-details` (added).

### HtmlBlock

- `/properties/showOn/x-details` (added).
- `/properties/visibleIfPresent/x-details` (added).

### HtmlBlockInput

- `/properties/showOn/x-details` (added).
- `/properties/visibleIfPresent/x-details` (added).

### HtmlSnapshot

- `/properties/html/x-details` (added).

### HtmlSnapshotInput

- `/properties/html/x-details` (added).

### HtmlTemplate

- `/properties/hasUnpublishedChanges/x-details` (added).
- `/properties/thumbnailUrl/x-details` (added).
- `/properties/translations` (added).
- `/required` (changed).

### HtmlTemplateVersion

- `/properties/translations` (added).
- `/required` (changed).

### IdentifyContactInput

- `/properties/dates/x-details` (added).
- `/properties/lists/x-details` (added).
- `/properties/topics/x-details` (added).

### ImageBlock

- `/properties/href/x-details` (added).
- `/properties/showOn/x-details` (added).
- `/properties/visibleIfPresent/x-details` (added).
- `/properties/width/x-details` (added).

### ImageBlockInput

- `/properties/href/x-details` (added).
- `/properties/showOn/x-details` (added).
- `/properties/visibleIfPresent/x-details` (added).
- `/properties/width/x-details` (added).

### ImageGroupBlock

- `/properties/showOn/x-details` (added).
- `/properties/visibleIfPresent/x-details` (added).

### ImageGroupBlockInput

- `/properties/showOn/x-details` (added).
- `/properties/visibleIfPresent/x-details` (added).

### ImageTextBlock

- `/properties/showOn/x-details` (added).
- `/properties/visibleIfPresent/x-details` (added).

### ImageTextBlockInput

- `/properties/showOn/x-details` (added).
- `/properties/visibleIfPresent/x-details` (added).

### ImportAssetInput

- `/properties/url/x-details` (added).

### InstallationCondition

- `/properties/appVersion` (added).
- `/properties/locale` (added).
- `/properties/osVersion` (added).

### InstallationConditionInput

- `/properties/appVersion` (added).
- `/properties/locale` (added).
- `/properties/osVersion` (added).

### Journey

- `/properties/exitConditions/items/oneOf/0/properties/includeEarlierEvents` (added).
- `/properties/exitConditions/items/oneOf/0/properties/matchTriggerProperty` (added).
- `/properties/maxEntries/x-details` (added).
- `/properties/minHoursBetweenSends` (added).
- `/properties/pendingAgentReview/x-details` (added).
- `/properties/steps/x-details` (added).
- `/required` (changed).

### JourneyActivationIssue

- `/properties/code/enum` (added).
- `/properties/code/type` (added).
- `/properties/code/x-details` (added).
- `/properties/code/x-errors` (added).
- `/properties/stepId/x-details` (added).

### JourneyEmailCounts

- `/properties/clickUntracked` (added).
- `/properties/openUntracked` (added).
- `/properties/openedByMachine/x-details` (added).
- `/properties/simulated/x-details` (added).
- `/required` (changed).

### JourneyEnrollment

- `/properties/currentStep/anyOf/0/properties/type` (added).
- `/properties/currentStep/anyOf/0/required` (changed).
- `/properties/nextAt` (added).
- `/required` (changed).

### JourneyListItem

- `/properties/maxEntries/x-details` (added).
- `/properties/pendingAgentReview/x-details` (added).

### JourneyMetrics

- `/properties/messages/properties/skipped/x-details` (added).
- `/properties/recovery` (added).
- `/properties/sms` (added).
- `/required` (changed).

### JourneySimulation

- `/properties/entry/properties/reason/anyOf/0/enum` (changed).
- `/properties/entry/properties/reason/x-details` (added).
- `/properties/path/items/properties/outcome/x-details` (added).
- `/properties/path/items/properties/planLimit` (added).

### JourneyStep

- `/anyOf` (changed).

### JourneyStepMetrics

- `/properties/steps/items/properties/emailByLanguage` (added).
- `/properties/steps/items/properties/sms` (added).

### JourneyTrigger

- `/oneOf/0/properties/reentry/oneOf` (changed).
- `/oneOf/0/properties/reentry/x-details` (added).
- `/oneOf/1/properties/reentry/oneOf` (changed).
- `/oneOf/1/properties/reentry/x-details` (added).
- `/oneOf/2/properties/reentry/oneOf` (changed).
- `/oneOf/2/properties/reentry/x-details` (added).
- `/oneOf/3/properties/reentry/oneOf` (changed).
- `/oneOf/3/properties/reentry/x-details` (added).
- `/oneOf/4/properties/reentry/oneOf` (changed).
- `/oneOf/4/properties/reentry/x-details` (added).
- `/oneOf/4/properties/where/x-details` (added).
- `/oneOf/5/properties/offset/x-details` (added).

### JourneyTriggerInput

- `/oneOf/0/properties/reentry/oneOf` (changed).
- `/oneOf/0/properties/reentry/x-details` (added).
- `/oneOf/1/properties/reentry/oneOf` (changed).
- `/oneOf/1/properties/reentry/x-details` (added).
- `/oneOf/2/properties/reentry/oneOf` (changed).
- `/oneOf/2/properties/reentry/x-details` (added).
- `/oneOf/3/properties/reentry/oneOf` (changed).
- `/oneOf/3/properties/reentry/x-details` (added).
- `/oneOf/4/properties/reentry/oneOf` (changed).
- `/oneOf/4/properties/reentry/x-details` (added).
- `/oneOf/4/properties/where/x-details` (added).
- `/oneOf/5/properties/offset/x-details` (added).

### ListBlock

- `/properties/showOn/x-details` (added).
- `/properties/visibleIfPresent/x-details` (added).

### ListBlockInput

- `/properties/showOn/x-details` (added).
- `/properties/visibleIfPresent/x-details` (added).

### ListCondition

- `/properties/listIds/x-details` (added).

### ListConditionInput

- `/properties/listIds/x-details` (added).

### MenuBlock

- `/properties/showOn/x-details` (added).
- `/properties/visibleIfPresent/x-details` (added).

### MenuBlockInput

- `/properties/showOn/x-details` (added).
- `/properties/visibleIfPresent/x-details` (added).

### MessageContent

- `/properties/push/anyOf/0/properties/overrides/properties/android/properties/channelId/x-details` (added).
- `/properties/push/anyOf/0/properties/overrides/properties/android/properties/urgency/x-details` (added).
- `/properties/push/anyOf/0/properties/overrides/properties/ios/properties/urgency/x-details` (added).
- `/properties/push/anyOf/0/properties/overrides/properties/web/properties/urgency/x-details` (added).
- `/properties/push/anyOf/0/properties/overrides/x-details` (added).
- `/properties/push/anyOf/0/properties/translations` (added).
- `/properties/push/anyOf/0/properties/urgency/x-details` (added).
- `/properties/sms` (added).
- `/required` (changed).

### MessageExportFilters

- `/properties/countedAfter` (added).
- `/properties/countedBefore` (added).

### MessageExportFiltersInput

- `/properties/countedAfter` (added).
- `/properties/countedBefore` (added).

### OutboundMessage

- `/properties/bounce/anyOf/0/$ref` (added).
- `/properties/bounce/anyOf/0/additionalProperties` (removed).
- `/properties/bounce/anyOf/0/properties` (removed).
- `/properties/bounce/anyOf/0/required` (removed).
- `/properties/bounce/anyOf/0/type` (removed).
- `/properties/clickTracked` (added).
- `/properties/contact/anyOf/0/properties/firstName` (added).
- `/properties/contact/anyOf/0/properties/lastName` (added).
- `/properties/contact/anyOf/0/required` (changed).
- `/properties/copy` (added).
- `/properties/failure/anyOf/0/properties/reason/x-details` (added).
- `/properties/language` (added).
- `/properties/openTracked` (added).
- `/properties/openedByMachine/x-details` (added).
- `/properties/simulated/x-details` (added).
- `/properties/skip/anyOf/0/properties/reason/x-details` (added).
- `/properties/sms` (added).
- `/properties/status/x-details` (added).
- `/required` (changed).

### Overview

- `/properties/conversions/properties/convertedRevenue` (added).
- `/properties/conversions/properties/revenueWithheld/x-details` (added).
- `/properties/conversions/required` (changed).
- `/properties/conversions/x-details` (added).
- `/properties/email/properties/rates/additionalProperties` (added).
- `/properties/email/properties/rates/properties` (added).
- `/properties/email/properties/rates/required` (added).
- `/properties/email/properties/rates/type` (added).
- `/properties/email/properties/rates/x-details` (added).
- `/properties/email/x-details` (added).
- `/properties/refunds/x-details` (added).
- `/properties/series/items/properties/convertedRevenue` (added).
- `/properties/series/items/properties/sms` (added).
- `/properties/series/items/required` (changed).
- `/properties/series/x-details` (added).
- `/properties/sms` (added).
- `/required` (changed).

### OverviewCounts

- `/properties/clickUntracked` (added).
- `/properties/failed/x-details` (added).
- `/properties/failedBeforeSending/x-details` (added).
- `/properties/feedbackObserved` (removed).
- `/properties/feedbackReceived` (added).
- `/properties/openUntracked` (added).
- `/properties/openedByMachine/x-details` (added).
- `/properties/simulated/x-details` (added).
- `/required` (changed).

### ProductBlock

- `/properties/href/x-details` (added).
- `/properties/showOn/x-details` (added).
- `/properties/visibleIfPresent/x-details` (added).

### ProductBlockInput

- `/properties/href/x-details` (added).
- `/properties/showOn/x-details` (added).
- `/properties/visibleIfPresent/x-details` (added).

### PushInstallation

- `/properties/appVersion` (added).
- `/properties/locale` (added).
- `/properties/osVersion` (added).
- `/properties/timezone` (added).
- `/required` (changed).

### PushProjectApp

- `/properties/credentialRefusal/x-details` (added).
- `/properties/sourceId` (added).
- `/required` (changed).

### QuoteBlock

- `/properties/showOn/x-details` (added).
- `/properties/visibleIfPresent/x-details` (added).

### QuoteBlockInput

- `/properties/showOn/x-details` (added).
- `/properties/visibleIfPresent/x-details` (added).

### RegisterPushInstallationInput

- `/anyOf/0/oneOf/0/properties/appVersion` (added).
- `/anyOf/0/oneOf/0/properties/locale` (added).
- `/anyOf/0/oneOf/0/properties/osVersion` (added).
- `/anyOf/0/oneOf/0/properties/targetKind/enum` (changed).
- `/anyOf/0/oneOf/0/properties/timezone` (added).
- `/anyOf/0/oneOf/1/properties/appVersion` (added).
- `/anyOf/0/oneOf/1/properties/locale` (added).
- `/anyOf/0/oneOf/1/properties/osVersion` (added).
- `/anyOf/0/oneOf/1/properties/timezone` (added).
- `/anyOf/1/properties/appVersion` (added).
- `/anyOf/1/properties/locale` (added).
- `/anyOf/1/properties/osVersion` (added).
- `/anyOf/1/properties/timezone` (added).

### RenderDesignContentInput

- `/properties/blocks/x-details` (added).
- `/properties/data/x-details` (added).

### RenderHtmlContentInput

- `/properties/context/x-details` (added).
- `/properties/data/x-details` (added).
- `/properties/html/x-details` (added).

### RenderTemplateInput

- `/properties/context/x-details` (added).
- `/properties/data/x-details` (added).
- `/properties/draft/x-details` (added).

### RepeatBlock

- `/properties/showOn/x-details` (added).
- `/properties/visibleIfPresent/x-details` (added).

### RepeatBlockInput

- `/properties/showOn/x-details` (added).
- `/properties/visibleIfPresent/x-details` (added).

### RfmSummary

- `/properties/currency/x-details` (added).
- `/properties/customers/x-details` (added).
- `/properties/prediction` (added).
- `/required` (changed).

### ScheduleCampaignInput

- `/oneOf/1/properties/ifTimeHasPassed/x-details` (added).
- `/oneOf/1/properties/localDateTime/x-details` (added).

### SectionBlock

- `/properties/backgroundImage/x-details` (added).
- `/properties/showOn/x-details` (added).
- `/properties/visibleIfPresent/x-details` (added).

### SectionBlockInput

- `/properties/backgroundImage/x-details` (added).
- `/properties/showOn/x-details` (added).
- `/properties/visibleIfPresent/x-details` (added).

### Segment

- `/properties/memberCount/x-details` (added).

### SegmentPreviewResult

- `/properties/reach/properties/sms` (added).
- `/properties/reach/required` (changed).

### SendDesignTemplateTestInput

- `/properties/blocks/x-details` (added).
- `/properties/data/x-details` (added).
- `/properties/toContactId` (added).
- `/required` (changed).

### SendHtmlTemplateTestInput

- `/properties/context/x-details` (added).
- `/properties/data/x-details` (added).
- `/properties/html/x-details` (added).
- `/properties/toContactId` (added).
- `/required` (changed).

### SendTransactionalInput

- `/properties/email/anyOf/0/properties/bcc` (added).
- `/properties/email/anyOf/0/properties/cc` (added).
- `/properties/email/anyOf/0/properties/language` (added).
- `/properties/email/anyOf/1/properties/bcc` (added).
- `/properties/email/anyOf/1/properties/cc` (added).
- `/properties/email/anyOf/1/properties/mergeTags` (added).
- `/properties/fallbackOrder/items/enum` (changed).
- `/properties/fallbackOrder/x-details` (added).
- `/properties/sendAt/x-details` (added).
- `/properties/sensitive/x-details` (added).
- `/properties/sms` (added).

### SendTransactionalMessagesBatchResult

- `/properties/results/items/anyOf/0/properties/skippedChannels/x-details` (added).
- `/properties/results/items/anyOf/0/properties/skippedCopies` (added).
- `/properties/results/items/anyOf/0/required` (changed).

### SendingDomain

- `/properties/checks/properties/bimi/anyOf/0/properties/certificateUrl/x-details` (added).
- `/properties/checks/properties/bimi/x-details` (added).
- `/properties/review` (added).
- `/properties/status/enum` (changed).
- `/properties/status/x-details` (added).
- `/required` (changed).

### SendingDomainDnsRecord

- `/properties/host/x-details` (added).
- `/properties/purpose/x-details` (added).

### SetContactConsentInput

- `/properties/sms` (added).
- `/properties/statement/x-details` (added).

### SetContactTopicInput

- `/properties/channels/propertyNames/enum` (changed).

### SharedBlock

- `/properties/blocks/x-details` (added).

### SharedBlockReference

- `/properties/showOn/x-details` (added).
- `/properties/visibleIfPresent/x-details` (added).

### SharedBlockReferenceInput

- `/properties/showOn/x-details` (added).
- `/properties/visibleIfPresent/x-details` (added).

### SharedBlockUsage

- `/properties/templates/items/properties/hasUnpublishedChanges/x-details` (added).

### SocialBlock

- `/properties/display/x-details` (added).
- `/properties/showOn/x-details` (added).
- `/properties/visibleIfPresent/x-details` (added).

### SocialBlockInput

- `/properties/display/x-details` (added).
- `/properties/showOn/x-details` (added).
- `/properties/visibleIfPresent/x-details` (added).

### SpacerBlock

- `/properties/showOn/x-details` (added).
- `/properties/visibleIfPresent/x-details` (added).

### SpacerBlockInput

- `/properties/showOn/x-details` (added).
- `/properties/visibleIfPresent/x-details` (added).

### Suppression

- `/properties/channel/const` (removed).
- `/properties/channel/enum` (added).

### SuppressionReason

- `/x-details` (added).

### SuppressionReasonInput

- `/x-details` (added).

### TemplateGallery

- `/properties/samples/items/properties/blocks/x-details` (added).
- `/properties/samples/items/properties/categories/x-details` (added).
- `/properties/samples/items/properties/previewText` (added).
- `/properties/samples/items/properties/subject` (added).
- `/properties/samples/items/required` (changed).

### TemplateListItem

- `/properties/hasUnpublishedChanges/x-details` (added).
- `/properties/thumbnailUrl/x-details` (added).

### TextBlock

- `/properties/showOn/x-details` (added).
- `/properties/visibleIfPresent/x-details` (added).

### TextBlockInput

- `/properties/showOn/x-details` (added).
- `/properties/visibleIfPresent/x-details` (added).

### TopicChoiceInput

- `/properties/channels/propertyNames/enum` (changed).

### TopicCondition

- `/properties/channel/enum` (changed).

### TopicConditionInput

- `/properties/channel/enum` (changed).

### TrackEventInput

- `/anyOf/0/properties/name/x-details` (added).
- `/anyOf/1/properties/name/x-details` (added).
- `/anyOf/2/properties/name/x-details` (added).

### TrackEventsBatchInput

- `/properties/events/items/properties/idempotencyKey/x-details` (added).

### TrackedEvent

- `/properties/expiresAt/x-details` (added).

### TransactionalCounts

- `/properties/awaitingReceipt` (added).
- `/required` (changed).

### TransactionalDefaults

- `/x-details` (added).

### TransactionalMessage

- `/properties/channel/enum` (changed).
- `/properties/copy` (added).
- `/properties/fallbackFor/x-details` (added).
- `/required` (changed).

### TransactionalPushInput

- `/properties/overrides/properties/android/properties/channelId/x-details` (added).
- `/properties/overrides/properties/android/properties/urgency/x-details` (added).
- `/properties/overrides/properties/ios/properties/urgency/x-details` (added).
- `/properties/overrides/properties/web/properties/urgency/x-details` (added).
- `/properties/overrides/x-details` (added).
- `/properties/translations` (added).
- `/properties/urgency/x-details` (added).

### TransactionalRecipientInput

- `/anyOf` (changed).

### TransactionalReport

- `/properties/all` (added).
- `/properties/email/properties/series/items/properties/awaitingReceipt` (added).
- `/properties/email/properties/series/items/required` (changed).
- `/properties/sms` (added).
- `/required` (changed).

### TransactionalSendResult

- `/properties/skippedChannels/x-details` (added).
- `/properties/skippedCopies` (added).
- `/required` (changed).

### TransactionalSkippedChannel

- `/properties/channel/enum` (changed).

### UpdateCampaignInput

- `/properties/allContacts/x-details` (added).
- `/properties/content/properties/email/properties/translations` (added).
- `/properties/content/properties/push/properties/overrides/properties/android/properties/channelId/x-details` (added).
- `/properties/content/properties/push/properties/overrides/properties/android/properties/urgency/x-details` (added).
- `/properties/content/properties/push/properties/overrides/properties/ios/properties/urgency/x-details` (added).
- `/properties/content/properties/push/properties/overrides/properties/web/properties/urgency/x-details` (added).
- `/properties/content/properties/push/properties/overrides/x-details` (added).
- `/properties/content/properties/push/properties/translations` (added).
- `/properties/content/properties/push/properties/urgency/x-details` (added).
- `/properties/content/properties/sms` (added).
- `/properties/tags/x-details` (added).

### UpdateContactInput

- `/properties/dates/x-details` (added).

### UpdateFormInput

- `/properties/captcha/x-details` (added).
- `/properties/consent/properties/sms` (added).
- `/properties/hiddenFields/x-details` (added).
- `/properties/location/x-details` (added).
- `/properties/notifyUserIds/x-details` (added).
- `/properties/share/x-details` (added).
- `/properties/slug/x-details` (added).

### UpdateJourneyInput

- `/properties/exitConditions/items/oneOf/0/properties/includeEarlierEvents` (added).
- `/properties/exitConditions/items/oneOf/0/properties/matchTriggerProperty` (added).
- `/properties/maxEntries/x-details` (added).
- `/properties/minHoursBetweenSends` (added).
- `/properties/steps/items/oneOf/0/properties/businessDays/x-details` (added).
- `/properties/steps/items/oneOf/0/properties/id/x-details` (added).
- `/properties/steps/items/oneOf/0/properties/nextStep/x-details` (added).
- `/properties/steps/items/oneOf/0/properties/until/properties/offset/x-details` (added).
- `/properties/steps/items/oneOf/1/properties/id/x-details` (added).
- `/properties/steps/items/oneOf/2/properties/id/x-details` (added).
- `/properties/steps/items/oneOf/2/properties/nextStep/x-details` (added).
- `/properties/steps/items/oneOf/3/oneOf` (changed).
- `/properties/steps/items/oneOf/4/properties/id/x-details` (added).
- `/properties/steps/items/oneOf/5/properties/id/x-details` (added).
- `/properties/steps/items/oneOf/6/properties/id/x-details` (added).
- `/properties/steps/items/oneOf/7/properties/id/x-details` (added).
- `/properties/steps/items/oneOf/7/properties/paths/description` (changed).
- `/properties/steps/items/oneOf/7/properties/paths/x-details` (added).
- `/properties/steps/items/oneOf/8/properties/id/x-details` (added).
- `/properties/steps/items/oneOf/8/properties/nextStep/x-details` (added).
- `/properties/steps/x-details` (added).
- `/properties/tags/x-details` (added).

### UpdateSharedBlockInput

- `/properties/blocks/x-details` (added).

### UpdateTemplateInput

- `/properties/blocks/x-details` (added).
- `/properties/html/x-details` (added).
- `/properties/tags/x-details` (added).
- `/properties/transactionalDefaults/x-details` (added).
- `/properties/translations` (added).

### UpdateWebhookInput

- `/properties/events/items/enum` (changed).
- `/properties/events/maxItems` (changed).
- `/properties/name` (added).

### UpdateWorkspaceInput

- `/properties/contactOptIn` (added).
- `/properties/currency` (added).
- `/properties/mailKind` (added).
- `/properties/website` (added).

### VideoBlock

- `/properties/href/x-details` (added).
- `/properties/showOn/x-details` (added).
- `/properties/visibleIfPresent/x-details` (added).

### VideoBlockInput

- `/properties/href/x-details` (added).
- `/properties/showOn/x-details` (added).
- `/properties/visibleIfPresent/x-details` (added).

### Webhook

- `/properties/destinationId` (added).
- `/properties/events/items/enum` (changed).
- `/properties/name` (added).
- `/properties/source/anyOf/0/enum` (changed).
- `/required` (changed).

### WebhookDelivery

- `/properties/eventType/enum` (changed).
- `/properties/failureReason/x-details` (added).
- `/properties/nextAttemptAt/x-details` (added).

### WebhookEventType

- `/properties/value/enum` (changed).

### Workspace

- `/properties/contactOptIn` (added).
- `/properties/currency` (added).
- `/properties/mailKind` (added).
- `/properties/website` (added).
- `/required` (changed).

## Other structural changes

See otherStructuralChanges and otherComponentStructuralChanges in comparison.json. Documentation changes can still carry behavioral guidance and should be reviewed; this tool does not prove deployed server behavior.
