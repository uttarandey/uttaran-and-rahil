# RIVAL · Play Store readiness and first revenue test

**18 December 2026 · Android 0.2.0 (5) · Offline playtest**

**Update for 0.3.0** — [P09 implementation and device results](P09.md) supersede the first-duel and saving gaps listed in this historical audit. The engineering and Android tests passed. See [the live checklist](../CHECKLIST.MD) for first-time player evidence and remaining release work.

## What the audit found in 0.2.0

| Area | Verified | Still open |
|---|---|---|
| Gameplay | Five opponents and five symmetric maps, Practice, auto rotation, manual duels, steering and Dash | Guided onboarding, continuous capture, complete phone matches, human difficulty and accessibility |
| Adaptation | Shared local history, recent weighting, public observations delayed by ten ticks, mirrored combat and device migration | Durable match IDs, fuller explanations, blind playtests and real-device results after recorded matches |
| Economy | Earned Tech Credits and Prisms, 12 cosmetics including two defaults, confirmation, rollback, no combat upgrades | Real-money products, merchant eligibility, payment verification, refunds and restoration |
| Android | Installed ARM64 development APK, API 26 minimum, API 36 target, no requested permissions in the inspected APK | Permanent identity, upload key, Play App Signing, release AAB, device coverage and Play distribution |
| Release | Test and replay evidence available locally | Privacy and reset UI, audience and content forms, listing, campaign, audio, stability and store acceptance |

The campaign, audio and remaining Commander abilities are project goals. Track them separately from Google's submission rules. The Unity route is optional for this native build. A count of checked boxes cannot predict release date or sales.

## P09 · First duel and reliable progress

The six scripted policies won 13 of 3,600 games against VEX across fresh and history conditions. These scripts are a regression baseline. Human completion and enjoyment remain unknown. A player can also retain nearly complete node progress during a contest. These two findings put first-match clarity and reliable outcomes ahead of selling items.

| Work | Acceptance test | Owner |
|---|---|---|
| P09.1 · Guided practice | Start with a fresh pilot. Complete each action, skip, replay and exit mid-step. Confirm no currency, XP, record or scouting changes. Keep direct Play available. | Gameplay |
| P09.2 · Capture | For each map check one tick short and exactly at the hold threshold. A contest or departure resets the attempt. Check shutdown and reopening on the last two maps. Show the same rule in the guide, ring and timer. | Simulation |
| P09.3–4 · Persistence | Give each regular duel a stable ID. Commit the outcome, rewards and scouting together. Interrupt before, during and after replacement of the save. Reload and deliver the same result again. Require one payout and one sample for a committed game, zero for an unfinished game. Test migration from v3 and restore from backup. | Save system |
| P09.5 · Results | Compare elapsed time, nodes, damage, rewards and the reported rival action against the simulation. Test a first game, weak evidence and a trend reversal. | UI and QA |
| P09.6–7 · Device and player tests | Use a disposable profile. Complete guided practice plus three full regular duels, including an offline rematch. Background, resume, cold start and verify totals. Record model, display, OS, build, failures and feedback. Include a smaller screen. | QA and playtesters |

Observe where a new player first needs help, whether they understand why a node reset, and whether they choose another duel. Keep counts and denominators for completions, first-match wins and voluntary rematches. Compare the same scenarios after tuning. Keep a record of issues and retests. Keep both teams' combat rules equal.

## P10 · Google Play internal testing

1. **Owner setup can start now.** Check developer identity, account type, creation date, production access, supported markets, contact details and audience in Play Console. Confirm ownership and availability of the permanent package name before uploading. Google treats [package names as permanent](https://support.google.com/googleplay/android-developer/answer/9859152?hl=en). The existing `com.rivalgame.nexus.dev` profile lives in its own app sandbox. A different ID starts with separate storage. Decide whether to provide an explicit transfer path before promising continuity.
2. **Engineering** should separate the RIVAL production configuration from RIVAL Dev, protect the upload key, generate a signed [Android App Bundle](https://developer.android.com/guide/app-bundle) and configure [Play App Signing](https://developer.android.com/studio/publish/app-signing). Verify a clean install and an upgrade from an earlier internal version delivered by Play. Check the generated APKs and the Play pre-launch report. Retest after adding any SDK.
3. **Compatibility** requires checking the actual release manifest against [Google's target API policy](https://support.google.com/googleplay/android-developer/answer/11926878?hl=en). The phone baseline at review is API 36. Follow [Android's 16 KB guidance](https://developer.android.com/guide/practices/page-sizes) for the bundle, generated APKs, native libraries and runtime. Test both page sizes. Record frame times, battery, memory, crashes, ANRs, text size, safe areas and touch accuracy on real devices.
4. **Privacy and listing** require an accessible public [privacy policy linked in the app and listing](https://support.google.com/googleplay/android-developer/answer/10144311?hl=en). Explain local pilot ID, callsign, inventory, device storage, save backups, match history, deletion and any future payment processing. Add a two-step local reset covering backups. Check the release binary and every SDK before answering [Data safety](https://support.google.com/googleplay/android-developer/answer/10787469?hl=en). Internal-only tests have a form exemption. Complete the form before closed testing, even for a fully local build. Prepare accurate screenshots, icon, feature graphic, description and support contact. Complete [app content declarations](https://support.google.com/googleplay/android-developer/answer/9859455?hl=en) for access, ads, audience and rating.
5. **Testing track** depends on the account. For a [personal account created after 13 November 2023](https://support.google.com/googleplay/android-developer/answer/14151465?hl=en), plan for at least 12 testers continuously opted in to a closed test for 14 days before applying for production access. Keep feedback, fixes and retest evidence. Internal testing alone does not satisfy this condition. Check the actual account dashboard for applicability. Meeting the minimum does not guarantee approval.

## P11 · Proposed first revenue experiment

Offer one optional **non-consumable cosmetic pack** containing a clearly previewed new armor finish and matching emblem. Keep the current earnable catalog intact. Keep the game playable offline and skip ads for this pilot. This makes the first paid offer easy to understand and restore. Product art, markets, price and activation remain owner decisions. No paid SKU or SDK is active.

- Verify merchant eligibility and set up a [payments profile](https://support.google.com/googleplay/android-developer/answer/7161426?hl=en), payout details and any requested tax information. Use [Google Play Billing for the digital offer](https://support.google.com/googleplay/android-developer/answer/9858738?hl=en). Confirm the supported library version at integration time.
- Fetch the localized price from Play. Disable the purchase action if product details are unavailable. Keep earned items usable. Avoid fabricated prices, urgency and competitive advantages.
- Verify the product and token on a secure service, grant once for a confirmed purchase, then acknowledge it. Pending or declined payments grant nothing. Reconcile ownership on resume, reinstall, refund or revocation. Keep store ownership separate from the local credit balance. Follow [purchase security guidance](https://developer.android.com/google/play/billing/security).
- Use [license testers and Play Billing Lab](https://developer.android.com/google/play/billing/test) for approved, pending, declined, canceled, repeated and interrupted flows. Demonstrate restoration and refund handling. Compare mirrored combat before and after equipping the paid cosmetic. Update privacy disclosures before expanding testing.
- Once live, compare paid orders, refunds and net proceeds against Play financial reports. When a valid denominator is available, measure first-purchase conversion as unique buyers divided by unique eligible players shown the offer for the same period. Review repeat play alongside sales. Exclude test orders and earned currency. Revenue remains unverified.

## Evidence and reproduction for 0.2.0

The audit used the shared C# simulation and view sources, Android project, existing phone captures and these local commands with the configured .NET SDK and Android build tools.

```powershell
dotnet run --project Tools/Standalone/Rival.Tests.csproj -c Release
dotnet run --file docs/ChecklistAudit.cs -c Release
Get-FileHash Builds/RIVAL-dev.apk -Algorithm SHA256
aapt dump badging Builds/RIVAL-dev.apk
apksigner verify --verbose --print-certs Builds/RIVAL-dev.apk
zipalign -c -P 16 -v 4 Builds/RIVAL-dev.apk
adb shell getconf PAGE_SIZE
```

- Both reruns passed. The 27 standalone tests include five steering groups, five lobby groups and six rival groups. The seven audit groups reproduced the prior output, including 3,600 replay comparisons. The [archived build report](../Builds/v0.2.0/Verification.txt) records the prior desktop smoke test and APK hash. This audit made no game build or installation.
- The OnePlus CPH2613 reported version 0.2.0 (5). The installed base APK and local artifact both hashed to `4805CFEB91340EE2342690ED2DA85E67B44D7BEBB23318A34F7133CB77AD1404`. Signature schemes v2/v3 passed with the Android Debug certificate. No AAB was present. ZIP alignment passed. All 10 ARM64 libraries had a minimum ELF LOAD alignment of 16,384 bytes with matching file and virtual address offsets modulo 16,384. This phone reported 4,096-byte pages. A 16 KB runtime test remains open.
- [Home](../Builds/OnePlus-v020-Home.png), [profile](../Builds/OnePlus-v020-Profile.png), [map picker](../Builds/OnePlus-v020-Rivals.png), [practice](../Builds/OnePlus-v020-Practice.png) and [scouting](../Builds/OnePlus-v020-Scouting.png) are previous device captures. The practice HUD identifies the sides with names and distinct emblems. The earlier Profile and Memory captures matched after cold restart. A test of fresh detailed scouting from a completed phone match remains open.
- `Tools/Standalone/RivalTests.cs` exercises mirrored combat, different hidden hands and charge, observation delay, adaptation, migration and recent-history reversal. `LobbyTests.cs` covers duplicate callbacks, failed purchases and unchanged combat. `Tools/Tests.cs` returns failure on a failed assertion and `Tools/FreeAndroid.ps1` stops before packaging. These checks cover tested behaviors. Persistent duplicate IDs, interruption recovery and a full human fairness study remain open.
