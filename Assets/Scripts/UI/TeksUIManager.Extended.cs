using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TeksMaster.Audio;
using TeksMaster.Characters;
using TeksMaster.Core;
using TeksMaster.Gameplay;
using TeksMaster.Shop;
using TeksMaster.Visuals;
using TeksMaster.World;

namespace TeksMaster.UI
{
    public partial class TeksUIManager
    {
        // In-Game HUD Current Mission Tracker
        private GameObject _missionTrackerPanel;
        private Outline _missionTrackerOutline;
        private Image _missionTrackerAccentBar;
        private Image _missionTrackerCategoryBg;
        private Text _missionTrackerCategoryText;
        private Image _missionTrackerStatusPillBg;
        private Text _missionTrackerStatusText;
        private Text _missionTrackerHeaderText;
        private Text _missionTrackerBodyText;
        private Text _missionTrackerRewardText;
        private GameObject _missionTrackerRewardRow;
        private GameObject _missionTrackerCoinChip;
        private Text _missionTrackerCoinText;
        private GameObject _missionTrackerGemChip;
        private Text _missionTrackerGemText;
        private Image _missionTrackerFillBar;

        // Navigation State
        private bool _openedSubModalFromStartScreen;
        private bool _openedSettingsFromPause;
        private bool _openedHowToPlayFromPause;

        // Start Screen & Title Sub-Modals
        private Outline _startAvatarFrameOutline;
        private Text _startProfileSummaryText;
        private GameObject _howToPlayModal;
        private GameObject _characterSelectModal;
        private Image _titlePlayerAvatarImg;
        private Text _titlePlayerNameText;
        private Text _titlePlayerStatsText;

        // Pause Menu ([Esc])
        private GameObject _pauseModal;
        private Image _pauseAvatarImg;
        private Text _pauseProfileNameText;
        private Text _pauseStatusText;

        // Settings Modal
        private GameObject _settingsModal;
        private Text _settingsMasterValText;
        private Slider _settingsMasterSlider;
        private Text _settingsBgmValText;
        private Slider _settingsBgmSlider;
        private Text _settingsSfxValText;
        private Slider _settingsSfxSlider;
        private Text _settingsMuteBtnText;
        private Image _settingsMuteBtnImg;
        private Text _settingsFullscreenBtnText;
        private Image _settingsFullscreenBtnImg;
        private GameObject _settingsGameMenuBtn;
        private RectTransform _settingsDoneBtnRt;

        // Exit Confirmation Modal
        private GameObject _exitConfirmModal;

        // Player Character Profile Modal ([U])
        private GameObject _profileModal;
        private Image _profileAvatarImg;
        private Text _profileNicknameText;
        private CurrencyPillPair _profileCurrencyPair;
        private Image _profileCharBtnImg;
        private Text _profileCharBtnText;
        private Text _profileCharSubText;
        private Text _profileRankTitleText;
        private Image _profileRankProgressFill;
        private Text _profileRankProgressText;
        private Text _profileCombatStatsText;
        private Text _profileProgressStatsText;
        private Image _profilePamatoFrame;
        private Image _profilePamatoPortrait;
        private Text _profilePamatoTitleText;
        private Text _profilePamatoStatsText;
        private Transform _profileBadgesRow;

        // Categorized Missions & Achievements Modal ([Q])
        private int _activeMissionTabIndex;
        private readonly Image[] _missionTabImages = new Image[6];
        private readonly Text[] _missionTabTexts = new Text[6];
        private CurrencyPillPair _questsCurrencyPair;

        // Championship Tournament Modal ([G])
        private GameObject _modesModal;
        private CurrencyPillPair _modesCurrencyPair;
        private Text _modesActiveStatusText;
        private Transform _modesHeroContainer;
        private Transform _modesStepperRow;
        private Transform _modesBracketRow;

        // Hidden Card Reveal Celebration Modal
        private GameObject _hiddenCardRevealModal;
        private Image _hiddenRevealCardFrame;
        private Image _hiddenRevealCardArt;
        private Text _hiddenRevealSpotText;
        private Text _hiddenRevealCardNameText;
        private Text _hiddenRevealMetaText;
        private Text _hiddenRevealBonusText;

        private void BuildExtendedUI()
        {
            CreateModesModal();
            CreatePauseModal();
            CreateSettingsModal();
            CreateProfileModal();
            CreateHiddenCardRevealModal();
            CreateExitConfirmModal();
            CreateCharacterSelectModal();
            CreateHowToPlayModal();
            RegisterAvatarProfileClickHandler(ToggleProfileModal);
        }

        private void HookExtendedEvents()
        {
            HiddenCardCollectible.OnHiddenCardCollected -= HandleHiddenCardCollected;
            HiddenCardCollectible.OnHiddenCardCollected += HandleHiddenCardCollected;

            if (PlayerController.Instance != null)
            {
                PlayerController.Instance.ExternalInteractHandlerActive = true;
                PlayerController.Instance.OnLockedGateInteracted -= HandleLockedGateInteracted;
                PlayerController.Instance.OnLockedGateInteracted += HandleLockedGateInteracted;
            }

            if (PlayerInventory.Instance != null)
            {
                PlayerInventory.Instance.OnAreaUnlocked -= HandleAreaUnlocked;
                PlayerInventory.Instance.OnAreaUnlocked += HandleAreaUnlocked;
                PlayerInventory.Instance.OnAreasChanged -= HandleAreasChanged;
                PlayerInventory.Instance.OnAreasChanged += HandleAreasChanged;
                PlayerInventory.Instance.OnAudioSettingsChanged -= HandleAudioSettingsChanged;
                PlayerInventory.Instance.OnAudioSettingsChanged += HandleAudioSettingsChanged;
            }

            if (TeksGameModeManager.Instance != null)
            {
                TeksGameModeManager.Instance.OnModeStateChanged -= HandleGameModeStateChanged;
                TeksGameModeManager.Instance.OnModeStateChanged += HandleGameModeStateChanged;
                TeksGameModeManager.Instance.OnModeCompleted -= HandleGameModeCompleted;
                TeksGameModeManager.Instance.OnModeCompleted += HandleGameModeCompleted;
            }
        }

        private void UnhookExtendedEvents()
        {
            HiddenCardCollectible.OnHiddenCardCollected -= HandleHiddenCardCollected;

            if (PlayerController.Instance != null)
            {
                PlayerController.Instance.OnLockedGateInteracted -= HandleLockedGateInteracted;
            }

            if (PlayerInventory.Instance != null)
            {
                PlayerInventory.Instance.OnAreaUnlocked -= HandleAreaUnlocked;
                PlayerInventory.Instance.OnAreasChanged -= HandleAreasChanged;
                PlayerInventory.Instance.OnAudioSettingsChanged -= HandleAudioSettingsChanged;
            }

            if (TeksGameModeManager.Instance != null)
            {
                TeksGameModeManager.Instance.OnModeStateChanged -= HandleGameModeStateChanged;
                TeksGameModeManager.Instance.OnModeCompleted -= HandleGameModeCompleted;
            }
        }

        private void RefreshExtendedUI()
        {
            RefreshMissionTrackerHud();

            if (_questsModal != null && _questsModal.activeSelf) PopulateQuestsModal();
            if (_modesModal != null && _modesModal.activeSelf) PopulateModesModal();
            if (_settingsModal != null && _settingsModal.activeSelf) RefreshSettingsModal();
            if (_profileModal != null && _profileModal.activeSelf) PopulateProfileModal();
        }

        // =====================================================================
        // 1. MATTE TITLE SCREEN (STARTING POINT) + CHARACTER & HOW TO PLAY MODALS
        // =====================================================================

        private void CreateStartScreen()
        {
            _startScreenRoot = new GameObject("StartGameScreen", typeof(RectTransform), typeof(Image));
            _startScreenRoot.transform.SetParent(_canvas.transform, false);
            var rootRt = _startScreenRoot.GetComponent<RectTransform>();
            StretchFull(rootRt, 0f);
            var rootImg = _startScreenRoot.GetComponent<Image>();
            rootImg.color = new Color(0.02f, 0.03f, 0.06f, 0.14f);
            rootImg.raycastTarget = false;

            // Left Matte Charcoal-Navy Menu Rail over the live 3D Barangay world
            var rail = new GameObject("TitleMenuRail", typeof(RectTransform), typeof(Image));
            rail.transform.SetParent(_startScreenRoot.transform, false);
            var railRt = rail.GetComponent<RectTransform>();
            railRt.anchorMin = new Vector2(0f, 0f);
            railRt.anchorMax = new Vector2(0f, 1f);
            railRt.offsetMin = Vector2.zero;
            railRt.offsetMax = new Vector2(436f, 0f);
            var railImg = rail.GetComponent<Image>();
            railImg.color = new Color(0.08f, 0.10f, 0.14f, 0.96f);

            var goldEdge = new GameObject("RailGoldEdge", typeof(RectTransform), typeof(Image));
            goldEdge.transform.SetParent(railRt, false);
            var edgeRt = goldEdge.GetComponent<RectTransform>();
            edgeRt.anchorMin = new Vector2(1f, 0f);
            edgeRt.anchorMax = new Vector2(1f, 1f);
            edgeRt.offsetMin = new Vector2(-3f, 0f);
            edgeRt.offsetMax = Vector2.zero;
            var edgeImg = goldEdge.GetComponent<Image>();
            edgeImg.color = new Color(0.88f, 0.68f, 0.22f, 1f);
            edgeImg.raycastTarget = false;

            // Brand Header
            var eyebrow = CreateText("TitleEyebrow", railRt, "FILIPINO STREET CARD GAME", 11, FontStyle.Bold, new Color(0.90f, 0.72f, 0.28f), TextAnchor.MiddleLeft);
            eyebrow.rectTransform.anchorMin = new Vector2(0f, 1f);
            eyebrow.rectTransform.anchorMax = new Vector2(1f, 1f);
            eyebrow.rectTransform.offsetMin = new Vector2(32f, -68f);
            eyebrow.rectTransform.offsetMax = new Vector2(-28f, -48f);

            var title = CreateText("GameTitle", railRt, "3D TEKS\nMASTER", 46, FontStyle.Bold, new Color(1.0f, 0.85f, 0.24f), TextAnchor.MiddleLeft);
            title.lineSpacing = 0.92f;
            title.rectTransform.anchorMin = new Vector2(0f, 1f);
            title.rectTransform.anchorMax = new Vector2(1f, 1f);
            title.rectTransform.offsetMin = new Vector2(30f, -184f);
            title.rectTransform.offsetMax = new Vector2(-24f, -72f);
            AddTextShadow(title.gameObject);

            var sub = CreateText("GameSub", railRt, "Barangay Showdown  •  Flick, Flip & Rule", 13, FontStyle.Bold, new Color(0.74f, 0.81f, 0.90f), TextAnchor.MiddleLeft);
            sub.rectTransform.anchorMin = new Vector2(0f, 1f);
            sub.rectTransform.anchorMax = new Vector2(1f, 1f);
            sub.rectTransform.offsetMin = new Vector2(32f, -214f);
            sub.rectTransform.offsetMax = new Vector2(-28f, -188f);

            var headerDivider = new GameObject("TitleHeaderDivider", typeof(RectTransform), typeof(Image));
            headerDivider.transform.SetParent(railRt, false);
            var divRt = headerDivider.GetComponent<RectTransform>();
            divRt.anchorMin = new Vector2(0f, 1f);
            divRt.anchorMax = new Vector2(1f, 1f);
            divRt.offsetMin = new Vector2(32f, -228f);
            divRt.offsetMax = new Vector2(-32f, -226f);
            var divImg = headerDivider.GetComponent<Image>();
            divImg.color = new Color(0.20f, 0.25f, 0.34f, 1f);
            divImg.raycastTarget = false;

            // Compact Matte Player Card (clickable shortcut to Character & Profile)
            var playerStrip = CreateRoundedPanel("TitlePlayerCard", railRt, new Color(0.12f, 0.15f, 0.21f, 1f), new Vector2(372f, 72f));
            playerStrip.anchorMin = new Vector2(0.5f, 1f);
            playerStrip.anchorMax = new Vector2(0.5f, 1f);
            playerStrip.pivot = new Vector2(0.5f, 1f);
            playerStrip.anchoredPosition = new Vector2(0f, -244f);
            AddOutline(playerStrip.gameObject, new Color(0.24f, 0.30f, 0.40f), 1.2f);
            var playerStripBtn = playerStrip.gameObject.AddComponent<Button>();
            ApplyButtonTint(playerStripBtn, new Color(0.12f, 0.15f, 0.21f, 1f));
            playerStripBtn.onClick.AddListener(() =>
            {
                TeksAudioManager.Instance?.PlayUiClick();
                OpenSubModalFromMainMenu(() =>
                {
                    if (_characterSelectModal != null) _characterSelectModal.SetActive(true);
                });
            });

            var miniAvatarFrame = CreateRoundedPanel("TitleMiniAvatarFrame", playerStrip, new Color(0.07f, 0.09f, 0.14f, 1f), new Vector2(52f, 52f));
            miniAvatarFrame.anchorMin = new Vector2(0f, 0.5f);
            miniAvatarFrame.anchorMax = new Vector2(0f, 0.5f);
            miniAvatarFrame.pivot = new Vector2(0f, 0.5f);
            miniAvatarFrame.anchoredPosition = new Vector2(10f, 0f);
            miniAvatarFrame.GetComponent<Image>().raycastTarget = false;
            AddOutline(miniAvatarFrame.gameObject, new Color(0.84f, 0.66f, 0.24f), 1.2f);

            _titlePlayerAvatarImg = CreateImage("TitleMiniAvatarImg", miniAvatarFrame, CharacterResourceGenerator.GetCharacterPortraitSprite(PlayerCharacterType.StreetKid));
            _titlePlayerAvatarImg.preserveAspect = true;
            StretchFull(_titlePlayerAvatarImg.rectTransform, 3f);

            _titlePlayerNameText = CreateText("TitlePlayerName", playerStrip, "TEKSMASTER  •  STREET KID", 15, FontStyle.Bold, new Color(1.0f, 0.90f, 0.48f), TextAnchor.MiddleLeft);
            _titlePlayerNameText.resizeTextForBestFit = true;
            _titlePlayerNameText.resizeTextMinSize = 12;
            _titlePlayerNameText.resizeTextMaxSize = 15;
            _titlePlayerNameText.rectTransform.anchorMin = new Vector2(0f, 0.5f);
            _titlePlayerNameText.rectTransform.anchorMax = new Vector2(1f, 1f);
            _titlePlayerNameText.rectTransform.offsetMin = new Vector2(74f, 0f);
            _titlePlayerNameText.rectTransform.offsetMax = new Vector2(-12f, -8f);
            AddTextShadow(_titlePlayerNameText.gameObject);

            _titlePlayerStatsText = CreateText("TitlePlayerStats", playerStrip, "0 Coins  •  0 Gems  •  0/41 Cards", 12, FontStyle.Normal, new Color(0.76f, 0.85f, 0.95f), TextAnchor.MiddleLeft);
            _titlePlayerStatsText.resizeTextForBestFit = true;
            _titlePlayerStatsText.resizeTextMinSize = 10;
            _titlePlayerStatsText.resizeTextMaxSize = 12;
            _titlePlayerStatsText.rectTransform.anchorMin = new Vector2(0f, 0f);
            _titlePlayerStatsText.rectTransform.anchorMax = new Vector2(1f, 0.5f);
            _titlePlayerStatsText.rectTransform.offsetMin = new Vector2(74f, 8f);
            _titlePlayerStatsText.rectTransform.offsetMax = new Vector2(-12f, 0f);

            // Clean 5-Button Matte Menu Stack
            CreateTitleRailButton(
                "StartPlayBtn",
                railRt,
                "PLAY",
                new Color(0.15f, 0.58f, 0.30f),
                new Color(0.28f, 0.78f, 0.44f),
                -362f,
                58f,
                22,
                null,
                null,
                OnStartPlayClicked,
                outlineDist: 1.5f
            );

            CreateTitleRailButton(
                "MenuCharacterBtn",
                railRt,
                "CHARACTER & PROFILE",
                new Color(0.15f, 0.20f, 0.29f),
                new Color(0.25f, 0.32f, 0.43f),
                -430f,
                48f,
                15,
                null,
                new Color(0.32f, 0.64f, 0.96f),
                () =>
                {
                    OpenSubModalFromMainMenu(() =>
                    {
                        if (_characterSelectModal != null) _characterSelectModal.SetActive(true);
                    });
                }
            );

            CreateTitleRailButton(
                "MenuHowToPlayBtn",
                railRt,
                "HOW TO PLAY",
                new Color(0.15f, 0.20f, 0.29f),
                new Color(0.25f, 0.32f, 0.43f),
                -490f,
                48f,
                15,
                null,
                new Color(0.95f, 0.76f, 0.24f),
                () =>
                {
                    OpenSubModalFromMainMenu(() =>
                    {
                        _openedHowToPlayFromPause = false;
                        if (_howToPlayModal != null) _howToPlayModal.SetActive(true);
                    });
                }
            );

            CreateTitleRailButton(
                "MenuSettingsBtn",
                railRt,
                "SETTINGS",
                new Color(0.15f, 0.20f, 0.29f),
                new Color(0.25f, 0.32f, 0.43f),
                -550f,
                48f,
                15,
                "settings",
                new Color(0.54f, 0.66f, 0.82f),
                () =>
                {
                    OpenSubModalFromMainMenu(() =>
                    {
                        _openedSettingsFromPause = false;
                        RefreshSettingsModal();
                        _settingsModal.SetActive(true);
                    });
                }
            );

            CreateTitleRailButton(
                "MenuExitBtn",
                railRt,
                "EXIT GAME",
                new Color(0.56f, 0.17f, 0.19f),
                new Color(0.76f, 0.28f, 0.30f),
                -618f,
                48f,
                15,
                null,
                null,
                OnExitGameClicked
            );

            // Bottom Control Hint Strip
            var controlsHint = CreateText(
                "TitleControlsHint",
                railRt,
                "WASD Move  •  E Interact  •  SPACE Flick  •  ESC Pause",
                11,
                FontStyle.Normal,
                new Color(0.54f, 0.62f, 0.72f),
                TextAnchor.MiddleLeft
            );
            controlsHint.resizeTextForBestFit = true;
            controlsHint.resizeTextMinSize = 9;
            controlsHint.resizeTextMaxSize = 11;
            controlsHint.rectTransform.anchorMin = new Vector2(0f, 0f);
            controlsHint.rectTransform.anchorMax = new Vector2(1f, 0f);
            controlsHint.rectTransform.offsetMin = new Vector2(28f, 22f);
            controlsHint.rectTransform.offsetMax = new Vector2(-28f, 46f);

            var initialChar = PlayerInventory.Instance != null ? PlayerInventory.Instance.SelectedCharacterType : PlayerCharacterType.StreetKid;
            SelectStartCharacterType(initialChar);

            ShowMainMenu();
        }

        private void CreateTitleRailButton(
            string name,
            RectTransform railRt,
            string label,
            Color bgColor,
            Color outlineColor,
            float yPos,
            float height,
            int fontSize,
            string iconName,
            Color? accentBarColor,
            Action onClick,
            float outlineDist = 1.2f)
        {
            var btn = CreateStyledMenuButton(
                name,
                railRt,
                label,
                bgColor,
                outlineColor,
                new Vector2(0f, yPos),
                new Vector2(372f, height),
                fontSize,
                iconName,
                onClick,
                accentBarColor: accentBarColor,
                outlineDist: outlineDist
            );
            var rt = btn.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f);
            rt.anchorMax = new Vector2(0.5f, 1f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(0f, yPos);
        }

        private void CreateCharacterSelectModal()
        {
            _characterSelectModal = CreateModalBackdrop("CharacterSelectModal", new Vector2(860f, 560f), out RectTransform window);
            window.GetComponent<Image>().color = new Color(0.09f, 0.11f, 0.16f, 0.99f);
            AddOutline(window.gameObject, new Color(0.30f, 0.37f, 0.48f), 1.6f);

            var headerBar = CreateRoundedPanel("CharHeaderBar", window, new Color(0.06f, 0.08f, 0.13f, 1f), Vector2.zero);
            headerBar.anchorMin = new Vector2(0f, 1f);
            headerBar.anchorMax = new Vector2(1f, 1f);
            headerBar.offsetMin = new Vector2(2f, -62f);
            headerBar.offsetMax = new Vector2(-2f, -2f);
            headerBar.GetComponent<Image>().raycastTarget = false;

            var headerGoldRule = CreateRoundedPanel("CharHeaderGoldRule", headerBar, new Color(0.90f, 0.72f, 0.24f), Vector2.zero);
            headerGoldRule.anchorMin = new Vector2(0f, 0f);
            headerGoldRule.anchorMax = new Vector2(1f, 0f);
            headerGoldRule.offsetMin = Vector2.zero;
            headerGoldRule.offsetMax = new Vector2(0f, 2f);
            headerGoldRule.GetComponent<Image>().raycastTarget = false;

            var headerTitle = CreateText("CharModalTitle", headerBar, "CHARACTER & NICKNAME", 24, FontStyle.Bold, new Color(1.0f, 0.85f, 0.24f), TextAnchor.MiddleLeft);
            headerTitle.rectTransform.anchorMin = new Vector2(0f, 0f);
            headerTitle.rectTransform.anchorMax = new Vector2(1f, 1f);
            headerTitle.rectTransform.offsetMin = new Vector2(24f, 4f);
            headerTitle.rectTransform.offsetMax = new Vector2(-80f, -4f);
            AddTextShadow(headerTitle.gameObject);

            var closeBtn = CreateButton("CloseCharModalBtn", headerBar, "X", new Color(0.76f, 0.20f, 0.22f), 17, CloseAllModals);
            var closeRt = closeBtn.GetComponent<RectTransform>();
            closeRt.anchorMin = new Vector2(1f, 0.5f);
            closeRt.anchorMax = new Vector2(1f, 0.5f);
            closeRt.anchoredPosition = new Vector2(-30f, 0f);
            closeRt.sizeDelta = new Vector2(36f, 36f);

            // Left Profile Card (280 x 404)
            var profileCard = CreateRoundedPanel("CharProfileCard", window, new Color(0.11f, 0.14f, 0.20f, 1f), new Vector2(280f, 404f));
            profileCard.anchorMin = new Vector2(0f, 1f);
            profileCard.anchorMax = new Vector2(0f, 1f);
            profileCard.pivot = new Vector2(0f, 1f);
            profileCard.anchoredPosition = new Vector2(24f, -76f);
            profileCard.GetComponent<Image>().raycastTarget = false;
            AddOutline(profileCard.gameObject, new Color(0.24f, 0.30f, 0.40f), 1.3f);

            var previewBox = CreateRoundedPanel("StartAvatarBox", profileCard, new Color(0.08f, 0.11f, 0.16f), new Vector2(136f, 136f));
            previewBox.anchorMin = new Vector2(0.5f, 1f);
            previewBox.anchorMax = new Vector2(0.5f, 1f);
            previewBox.pivot = new Vector2(0.5f, 1f);
            previewBox.anchoredPosition = new Vector2(0f, -18f);
            AddOutline(previewBox.gameObject, new Color(0.95f, 0.78f, 0.28f), 2f);
            _startAvatarFrameOutline = previewBox.GetComponent<Outline>();

            var previewInner = CreateRoundedPanel("AvatarInnerMatte", previewBox, new Color(0.05f, 0.08f, 0.12f), Vector2.zero);
            StretchFull(previewInner, 4f);
            _startPreviewPortrait = CreateImage("StartAvatarImg", previewInner, CharacterResourceGenerator.GetCharacterPortraitSprite(PlayerCharacterType.StreetKid));
            _startPreviewPortrait.preserveAspect = true;
            StretchFull(_startPreviewPortrait.rectTransform, 4f);

            _startCharacterDescText = CreateText("StartCharDesc", profileCard, "", 14, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            _startCharacterDescText.supportRichText = true;
            _startCharacterDescText.lineSpacing = 1.15f;
            _startCharacterDescText.rectTransform.anchorMin = new Vector2(0.5f, 1f);
            _startCharacterDescText.rectTransform.anchorMax = new Vector2(0.5f, 1f);
            _startCharacterDescText.rectTransform.pivot = new Vector2(0.5f, 1f);
            _startCharacterDescText.rectTransform.anchoredPosition = new Vector2(0f, -162f);
            _startCharacterDescText.rectTransform.sizeDelta = new Vector2(248f, 44f);

            var nickLbl = CreateText("NickLbl", profileCard, "NICKNAME", 11, FontStyle.Bold, new Color(0.72f, 0.82f, 0.94f), TextAnchor.MiddleCenter);
            nickLbl.rectTransform.anchorMin = new Vector2(0.5f, 1f);
            nickLbl.rectTransform.anchorMax = new Vector2(0.5f, 1f);
            nickLbl.rectTransform.pivot = new Vector2(0.5f, 1f);
            nickLbl.rectTransform.anchoredPosition = new Vector2(0f, -214f);
            nickLbl.rectTransform.sizeDelta = new Vector2(244f, 18f);

            var inputBg = CreateRoundedPanel("NicknameInputBg", profileCard, new Color(0.06f, 0.08f, 0.13f, 1f), new Vector2(244f, 38f));
            inputBg.anchorMin = new Vector2(0.5f, 1f);
            inputBg.anchorMax = new Vector2(0.5f, 1f);
            inputBg.pivot = new Vector2(0.5f, 1f);
            inputBg.anchoredPosition = new Vector2(0f, -236f);
            AddOutline(inputBg.gameObject, new Color(0.36f, 0.56f, 0.84f), 1.5f);

            _nicknameInput = inputBg.gameObject.AddComponent<InputField>();
            _nicknameInput.characterLimit = 18;
            var placeholderTxt = CreateText("Placeholder", inputBg, "Enter nickname...", 15, FontStyle.Italic, new Color(0.55f, 0.60f, 0.70f), TextAnchor.MiddleCenter);
            StretchFull(placeholderTxt.rectTransform, 6f);
            var inputText = CreateText("Text", inputBg, "", 17, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            StretchFull(inputText.rectTransform, 6f);
            _nicknameInput.textComponent = inputText;
            _nicknameInput.placeholder = placeholderTxt;
            _nicknameInput.text = PlayerInventory.Instance != null ? PlayerInventory.Instance.PlayerNickname : "TeksMaster";

            var summaryPill = CreateRoundedPanel("ProfileSummaryPill", profileCard, new Color(0.07f, 0.10f, 0.15f, 1f), new Vector2(244f, 40f));
            summaryPill.anchorMin = new Vector2(0.5f, 1f);
            summaryPill.anchorMax = new Vector2(0.5f, 1f);
            summaryPill.pivot = new Vector2(0.5f, 1f);
            summaryPill.anchoredPosition = new Vector2(0f, -296f);
            summaryPill.GetComponent<Image>().raycastTarget = false;
            AddOutline(summaryPill.gameObject, new Color(0.22f, 0.28f, 0.38f), 1.1f);
            _startProfileSummaryText = CreateText("ProfileSummaryTxt", summaryPill, "Kalye Rookie  •  0/41 Cards  •  0 Wins", 11, FontStyle.Bold, new Color(0.76f, 0.88f, 0.98f), TextAnchor.MiddleCenter);
            _startProfileSummaryText.resizeTextForBestFit = true;
            _startProfileSummaryText.resizeTextMinSize = 9;
            _startProfileSummaryText.resizeTextMaxSize = 11;
            StretchFull(_startProfileSummaryText.rectTransform, 6f);

            // Right Card: 4x2 Character Roster (516 x 404)
            var rosterCard = CreateRoundedPanel("CharRosterCard", window, new Color(0.11f, 0.14f, 0.20f, 1f), new Vector2(516f, 404f));
            rosterCard.anchorMin = new Vector2(1f, 1f);
            rosterCard.anchorMax = new Vector2(1f, 1f);
            rosterCard.pivot = new Vector2(1f, 1f);
            rosterCard.anchoredPosition = new Vector2(-24f, -76f);
            rosterCard.GetComponent<Image>().raycastTarget = false;
            AddOutline(rosterCard.gameObject, new Color(0.24f, 0.30f, 0.40f), 1.3f);

            var charLbl = CreateText("CharTypeLbl", rosterCard, "CHOOSE YOUR BARANGAY STYLE", 14, FontStyle.Bold, new Color(1.0f, 0.85f, 0.28f), TextAnchor.MiddleLeft);
            charLbl.rectTransform.anchorMin = new Vector2(0f, 1f);
            charLbl.rectTransform.anchorMax = new Vector2(1f, 1f);
            charLbl.rectTransform.offsetMin = new Vector2(16f, -36f);
            charLbl.rectTransform.offsetMax = new Vector2(-16f, -10f);
            AddTextShadow(charLbl.gameObject);

            for (int i = 0; i < TeksCharacterPresets.Count; i++)
            {
                var preset = TeksCharacterPresets.All[i];
                int col = i % 4;
                int row = i / 4;
                float tileX = 15f + col * 124f;
                float tileY = -46f - row * 168f;

                var capturedType = preset.Type;
                var cBtn = CreateButton("StartCharBtn_" + i, rosterCard, "", new Color(0.14f, 0.17f, 0.24f), 11, () => SelectStartCharacterType(capturedType));
                var cRt = cBtn.GetComponent<RectTransform>();
                cRt.anchorMin = new Vector2(0f, 1f);
                cRt.anchorMax = new Vector2(0f, 1f);
                cRt.pivot = new Vector2(0f, 1f);
                cRt.anchoredPosition = new Vector2(tileX, tileY);
                cRt.sizeDelta = new Vector2(114f, 154f);
                ApplyButtonTint(cBtn, new Color(0.14f, 0.17f, 0.24f));
                AddOutline(cBtn.gameObject, new Color(0.26f, 0.32f, 0.42f), 1.2f);
                _startCharacterBtnImgs[i] = cBtn.GetComponent<Image>();
                _startCharacterBtnOutlines[i] = cBtn.GetComponent<Outline>();

                var tileMatte = CreateRoundedPanel("TilePortraitFrame", cRt, new Color(0.07f, 0.09f, 0.14f, 1f), new Vector2(86f, 86f));
                tileMatte.anchorMin = new Vector2(0.5f, 1f);
                tileMatte.anchorMax = new Vector2(0.5f, 1f);
                tileMatte.pivot = new Vector2(0.5f, 1f);
                tileMatte.anchoredPosition = new Vector2(0f, -12f);
                tileMatte.GetComponent<Image>().raycastTarget = false;
                AddOutline(tileMatte.gameObject, new Color(1f, 1f, 1f, 0.14f), 1f);

                var tilePortrait = CreateImage("TilePortrait", tileMatte, CharacterResourceGenerator.GetCharacterPortraitSprite(preset.Type));
                tilePortrait.preserveAspect = true;
                StretchFull(tilePortrait.rectTransform, 4f);

                var nameStrip = CreateRoundedPanel("TileLabelStrip", cRt, new Color(0.07f, 0.09f, 0.14f, 0.94f), new Vector2(102f, 36f));
                nameStrip.anchorMin = new Vector2(0.5f, 0f);
                nameStrip.anchorMax = new Vector2(0.5f, 0f);
                nameStrip.pivot = new Vector2(0.5f, 0f);
                nameStrip.anchoredPosition = new Vector2(0f, 8f);
                nameStrip.GetComponent<Image>().raycastTarget = false;

                var cTxt = CreateText("TileName", nameStrip, preset.DisplayName.ToUpper(), 11, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
                cTxt.resizeTextForBestFit = true;
                cTxt.resizeTextMinSize = 9;
                cTxt.resizeTextMaxSize = 11;
                StretchFull(cTxt.rectTransform, 3f);
                AddTextShadow(cTxt.gameObject);
            }

            // Bottom Save & Back Button
            var saveBackBtn = CreateStyledMenuButton(
                "CharSaveBackBtn",
                window,
                "SAVE & BACK",
                new Color(0.15f, 0.58f, 0.30f),
                new Color(0.30f, 0.78f, 0.46f),
                new Vector2(0f, 20f),
                new Vector2(260f, 44f),
                16,
                null,
                () =>
                {
                    string nick = _nicknameInput != null ? _nicknameInput.text : "TeksMaster";
                    PlayerInventory.Instance?.StartGameWithProfile(nick, _pendingStartCharacterType);
                    CloseAllModals();
                }
            );
            var sbRt = saveBackBtn.GetComponent<RectTransform>();
            sbRt.anchorMin = new Vector2(0.5f, 0f);
            sbRt.anchorMax = new Vector2(0.5f, 0f);
            sbRt.pivot = new Vector2(0.5f, 0f);
            sbRt.anchoredPosition = new Vector2(0f, 20f);

            _characterSelectModal.SetActive(false);
        }

        private void CreateHowToPlayModal()
        {
            _howToPlayModal = CreateModalBackdrop("HowToPlayModal", new Vector2(780f, 560f), out RectTransform window);
            window.GetComponent<Image>().color = new Color(0.09f, 0.11f, 0.16f, 0.99f);
            AddOutline(window.gameObject, new Color(0.30f, 0.37f, 0.48f), 1.6f);

            var headerBar = CreateRoundedPanel("HtpHeaderBar", window, new Color(0.06f, 0.08f, 0.13f, 1f), Vector2.zero);
            headerBar.anchorMin = new Vector2(0f, 1f);
            headerBar.anchorMax = new Vector2(1f, 1f);
            headerBar.offsetMin = new Vector2(2f, -62f);
            headerBar.offsetMax = new Vector2(-2f, -2f);
            headerBar.GetComponent<Image>().raycastTarget = false;

            var headerGoldRule = CreateRoundedPanel("HtpHeaderGoldRule", headerBar, new Color(0.90f, 0.72f, 0.24f), Vector2.zero);
            headerGoldRule.anchorMin = new Vector2(0f, 0f);
            headerGoldRule.anchorMax = new Vector2(1f, 0f);
            headerGoldRule.offsetMin = Vector2.zero;
            headerGoldRule.offsetMax = new Vector2(0f, 2f);
            headerGoldRule.GetComponent<Image>().raycastTarget = false;

            var headerTitle = CreateText("HtpTitle", headerBar, "HOW TO PLAY", 24, FontStyle.Bold, new Color(1.0f, 0.85f, 0.24f), TextAnchor.MiddleLeft);
            headerTitle.rectTransform.anchorMin = new Vector2(0f, 0f);
            headerTitle.rectTransform.anchorMax = new Vector2(1f, 1f);
            headerTitle.rectTransform.offsetMin = new Vector2(24f, 4f);
            headerTitle.rectTransform.offsetMax = new Vector2(-80f, -4f);
            AddTextShadow(headerTitle.gameObject);

            var closeBtn = CreateButton("CloseHtpBtn", headerBar, "X", new Color(0.76f, 0.20f, 0.22f), 17, CloseHowToPlayModal);
            var closeRt = closeBtn.GetComponent<RectTransform>();
            closeRt.anchorMin = new Vector2(1f, 0.5f);
            closeRt.anchorMax = new Vector2(1f, 0.5f);
            closeRt.anchoredPosition = new Vector2(-30f, 0f);
            closeRt.sizeDelta = new Vector2(36f, 36f);

            CreateHowToPlayCard(
                window,
                "1. CONTROLS & EXPLORATION",
                "• <b>WASD / Arrow Keys</b>: Walk around the Barangay\n" +
                "• <b>Right-Click + Drag</b>: Rotate camera\n" +
                "• <b>E</b>: Challenge NPCs & open Sari-Sari Store\n" +
                "• <b>I / F / Q / G / P</b>: Inventory, Fusion, Missions, Tournament & Shop\n" +
                "• <b>ESC</b>: Pause Game",
                new Color(0.32f, 0.64f, 0.96f),
                new Vector2(25f, -78f)
            );

            CreateHowToPlayCard(
                window,
                "2. 2-CARD TEKS RULES",
                "• Every battle uses <b>2 cards</b>: your Pamato vs the rival's Pamato.\n" +
                "• <b>CHUB (Face-Up)</b> beats <b>CHA (Face-Down)</b>!\n" +
                "• Same sides (both Chub or both Cha) = <b>TABLA (Tie)</b> and automatic retry.\n" +
                "• You always keep your Pamato cards — win Coins & Gems!",
                new Color(0.95f, 0.76f, 0.24f),
                new Vector2(399f, -78f)
            );

            CreateHowToPlayCard(
                window,
                "3. FLICKING & TIMING",
                "• Pick a Coin Wager or Free Match before throwing.\n" +
                "• Press <b>SPACE</b> when the curved meter hits the green <b>Sweet Spot</b>!\n" +
                "• Great timing gives higher throws and faster air flips.\n" +
                "• Higher card rarity and star rank boost your Chub odds!",
                new Color(0.24f, 0.78f, 0.44f),
                new Vector2(25f, -280f)
            );

            CreateHowToPlayCard(
                window,
                "4. COLLECT, FUSE & RULE",
                "• Visit <b>Aling Nena's Sari-Sari Store</b> for singles, packs & Daily Free Draws.\n" +
                "• Open <b>Fusion Lab [F]</b> to fuse duplicates and raise card stars.\n" +
                "• Beat Barangay rivals to unlock all <b>5 Areas</b>.\n" +
                "• Enter the <b>Tournament [G]</b> to prove you're the Teks Master!",
                new Color(0.70f, 0.44f, 0.96f),
                new Vector2(399f, -280f)
            );

            var gotItBtn = CreateStyledMenuButton(
                "HtpGotItBtn",
                window,
                "GOT IT!",
                new Color(0.15f, 0.58f, 0.30f),
                new Color(0.30f, 0.78f, 0.46f),
                new Vector2(0f, 22f),
                new Vector2(240f, 44f),
                16,
                null,
                CloseHowToPlayModal
            );
            var giRt = gotItBtn.GetComponent<RectTransform>();
            giRt.anchorMin = new Vector2(0.5f, 0f);
            giRt.anchorMax = new Vector2(0.5f, 0f);
            giRt.pivot = new Vector2(0.5f, 0f);
            giRt.anchoredPosition = new Vector2(0f, 22f);

            _howToPlayModal.SetActive(false);
        }

        private void CloseHowToPlayModal()
        {
            if (_howToPlayModal != null) _howToPlayModal.SetActive(false);
            if (_openedHowToPlayFromPause)
            {
                _openedHowToPlayFromPause = false;
                if (_pauseModal != null) _pauseModal.SetActive(true);
                SyncPlayerMovementLock();
                return;
            }
            CloseAllModals();
        }

        private void CreateHowToPlayCard(RectTransform parent, string title, string body, Color accentColor, Vector2 topLeftPos)
        {
            var card = CreateRoundedPanel("HtpCard_" + title, parent, new Color(0.12f, 0.15f, 0.21f, 1f), new Vector2(356f, 186f));
            card.anchorMin = new Vector2(0f, 1f);
            card.anchorMax = new Vector2(0f, 1f);
            card.pivot = new Vector2(0f, 1f);
            card.anchoredPosition = topLeftPos;
            card.GetComponent<Image>().raycastTarget = false;
            AddOutline(card.gameObject, new Color(0.24f, 0.30f, 0.40f), 1.2f);

            var accentBar = new GameObject("AccentBar", typeof(RectTransform), typeof(Image));
            accentBar.transform.SetParent(card, false);
            var barRt = accentBar.GetComponent<RectTransform>();
            barRt.anchorMin = new Vector2(0f, 0f);
            barRt.anchorMax = new Vector2(0f, 1f);
            barRt.offsetMin = new Vector2(0f, 8f);
            barRt.offsetMax = new Vector2(4f, -8f);
            var barImg = accentBar.GetComponent<Image>();
            barImg.color = accentColor;
            barImg.raycastTarget = false;

            var titleTxt = CreateText("Title", card, title, 14, FontStyle.Bold, accentColor, TextAnchor.MiddleLeft);
            titleTxt.rectTransform.anchorMin = new Vector2(0f, 1f);
            titleTxt.rectTransform.anchorMax = new Vector2(1f, 1f);
            titleTxt.rectTransform.offsetMin = new Vector2(16f, -38f);
            titleTxt.rectTransform.offsetMax = new Vector2(-14f, -10f);
            AddTextShadow(titleTxt.gameObject);

            var bodyTxt = CreateText("Body", card, body, 13, FontStyle.Normal, new Color(0.86f, 0.91f, 0.98f), TextAnchor.UpperLeft);
            bodyTxt.supportRichText = true;
            bodyTxt.lineSpacing = 1.24f;
            bodyTxt.resizeTextForBestFit = true;
            bodyTxt.resizeTextMinSize = 10;
            bodyTxt.resizeTextMaxSize = 13;
            bodyTxt.rectTransform.anchorMin = new Vector2(0f, 0f);
            bodyTxt.rectTransform.anchorMax = new Vector2(1f, 1f);
            bodyTxt.rectTransform.offsetMin = new Vector2(16f, 12f);
            bodyTxt.rectTransform.offsetMax = new Vector2(-14f, -42f);
        }

        private Button CreateStyledMenuButton(
            string name,
            Transform parent,
            string label,
            Color bgColor,
            Color outlineColor,
            Vector2 anchoredPos,
            Vector2 size,
            int fontSize,
            string iconName,
            Action onClick,
            string rightIconName = null,
            Color? accentBarColor = null,
            float outlineDist = 1.2f)
        {
            var btn = CreateButton(name, parent, "", bgColor, fontSize, onClick);
            var rt = btn.GetComponent<RectTransform>();
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;
            ApplyButtonTint(btn, bgColor);
            AddOutline(btn.gameObject, outlineColor, outlineDist);

            // Subtle matte bottom bevel lip (replaces glossy glass sheen)
            var bottomLip = new GameObject("BottomLip", typeof(RectTransform), typeof(Image));
            bottomLip.transform.SetParent(rt, false);
            var lipRt = bottomLip.GetComponent<RectTransform>();
            lipRt.anchorMin = new Vector2(0f, 0f);
            lipRt.anchorMax = new Vector2(1f, 0f);
            lipRt.offsetMin = new Vector2(2f, 0f);
            lipRt.offsetMax = new Vector2(-2f, 3f);
            var lipImg = bottomLip.GetComponent<Image>();
            lipImg.color = new Color(0f, 0f, 0f, 0.24f);
            lipImg.raycastTarget = false;

            if (accentBarColor.HasValue)
            {
                var accent = new GameObject("LeftAccentBar", typeof(RectTransform), typeof(Image));
                accent.transform.SetParent(rt, false);
                var acRt = accent.GetComponent<RectTransform>();
                acRt.anchorMin = new Vector2(0f, 0f);
                acRt.anchorMax = new Vector2(0f, 1f);
                acRt.offsetMin = new Vector2(0f, 6f);
                acRt.offsetMax = new Vector2(4f, -6f);
                var acImg = accent.GetComponent<Image>();
                acImg.color = accentBarColor.Value;
                acImg.raycastTarget = false;
            }

            float leftPad = accentBarColor.HasValue ? 14f : 8f;
            float rightPad = 8f;
            if (!string.IsNullOrEmpty(iconName))
            {
                var ic = CreateImage("LeftIcon", rt, CardArtGenerator.GetUIIconSprite(iconName));
                ic.preserveAspect = true;
                ic.rectTransform.anchorMin = new Vector2(0f, 0.5f);
                ic.rectTransform.anchorMax = new Vector2(0f, 0.5f);
                ic.rectTransform.anchoredPosition = new Vector2(24f, 0f);
                ic.rectTransform.sizeDelta = new Vector2(20f, 20f);
                leftPad = 40f;
            }
            if (!string.IsNullOrEmpty(rightIconName))
            {
                var ric = CreateImage("RightIcon", rt, CardArtGenerator.GetUIIconSprite(rightIconName));
                ric.preserveAspect = true;
                ric.rectTransform.anchorMin = new Vector2(1f, 0.5f);
                ric.rectTransform.anchorMax = new Vector2(1f, 0.5f);
                ric.rectTransform.anchoredPosition = new Vector2(-24f, 0f);
                ric.rectTransform.sizeDelta = new Vector2(20f, 20f);
                rightPad = 40f;
            }

            var lbl = CreateText("Label", rt, label, fontSize, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            lbl.resizeTextForBestFit = true;
            lbl.resizeTextMinSize = Mathf.Max(10, fontSize - 3);
            lbl.resizeTextMaxSize = fontSize;
            lbl.rectTransform.anchorMin = Vector2.zero;
            lbl.rectTransform.anchorMax = Vector2.one;
            lbl.rectTransform.offsetMin = new Vector2(leftPad, 2f);
            lbl.rectTransform.offsetMax = new Vector2(-rightPad, -2f);
            AddTextShadow(lbl.gameObject);

            return btn;
        }

        private void RefreshTitlePlayerStrip()
        {
            var inv = PlayerInventory.Instance;
            var preset = TeksCharacterPresets.GetPreset(_pendingStartCharacterType);
            string nick = inv != null && !string.IsNullOrWhiteSpace(inv.PlayerNickname) ? inv.PlayerNickname : "TeksMaster";

            if (_titlePlayerAvatarImg != null)
            {
                _titlePlayerAvatarImg.sprite = CharacterResourceGenerator.GetCharacterPortraitSprite(_pendingStartCharacterType);
            }
            if (_titlePlayerNameText != null)
            {
                _titlePlayerNameText.text = $"{nick.ToUpper()}  •  {preset.DisplayName.ToUpper()}";
            }
            if (inv != null)
            {
                int ownedCount = inv.OwnedCards != null ? inv.OwnedCards.Count : 0;
                int totalCards = TeksDatabase.AllCards != null ? TeksDatabase.AllCards.Count : 41;
                if (_titlePlayerStatsText != null)
                {
                    _titlePlayerStatsText.text = $"{inv.Coins:N0} Coins  •  {inv.Gems:N0} Gems  •  {ownedCount}/{totalCards} Cards";
                }
                if (_startProfileSummaryText != null)
                {
                    _startProfileSummaryText.text = $"{inv.GetBarangayRankTitle()}  •  {ownedCount}/{totalCards} Cards  •  {inv.MatchesWon} Wins";
                }
            }
        }

        public void ShowMainMenu()
        {
            _openedSubModalFromStartScreen = false;
            _openedSettingsFromPause = false;
            _openedHowToPlayFromPause = false;

            CloseCardPickerModal();
            if (_inventoryModal != null) _inventoryModal.SetActive(false);
            if (_shopModal != null) _shopModal.SetActive(false);
            if (_questsModal != null) _questsModal.SetActive(false);
            if (_modesModal != null) _modesModal.SetActive(false);
            if (_pauseModal != null) _pauseModal.SetActive(false);
            if (_settingsModal != null) _settingsModal.SetActive(false);
            if (_profileModal != null) _profileModal.SetActive(false);
            if (_hiddenCardRevealModal != null) _hiddenCardRevealModal.SetActive(false);
            if (_exitConfirmModal != null) _exitConfirmModal.SetActive(false);
            if (_characterSelectModal != null) _characterSelectModal.SetActive(false);
            if (_howToPlayModal != null) _howToPlayModal.SetActive(false);

            if (PlayerInventory.Instance != null)
            {
                var inv = PlayerInventory.Instance;
                if (_nicknameInput != null) _nicknameInput.text = inv.PlayerNickname;
                SelectStartCharacterType(inv.SelectedCharacterType);
            }

            if (_startScreenRoot != null) _startScreenRoot.SetActive(true);
            RefreshTitlePlayerStrip();
            if (Camera.main != null)
            {
                var camFollow = Camera.main.GetComponent<CameraFollowController>();
                if (camFollow != null) camFollow.IsTitleCameraActive = true;
            }
            SyncPlayerMovementLock();
        }

        private void OpenSubModalFromMainMenu(Action openAction)
        {
            string nick = _nicknameInput != null
                ? _nicknameInput.text
                : (PlayerInventory.Instance != null ? PlayerInventory.Instance.PlayerNickname : "TeksMaster");
            PlayerInventory.Instance?.StartGameWithProfile(nick, _pendingStartCharacterType);

            _openedSubModalFromStartScreen = true;
            if (_startScreenRoot != null) _startScreenRoot.SetActive(false);
            openAction?.Invoke();
            SyncPlayerMovementLock();
        }

        private void StartGameFromMenuIfNeeded()
        {
            if (_openedSubModalFromStartScreen || (_startScreenRoot != null && _startScreenRoot.activeSelf))
            {
                string nick = _nicknameInput != null
                    ? _nicknameInput.text
                    : (PlayerInventory.Instance != null ? PlayerInventory.Instance.PlayerNickname : "TeksMaster");
                PlayerInventory.Instance?.StartGameWithProfile(nick, _pendingStartCharacterType);
                _openedSubModalFromStartScreen = false;
                if (_startScreenRoot != null) _startScreenRoot.SetActive(false);
                if (Camera.main != null)
                {
                    var camFollow = Camera.main.GetComponent<CameraFollowController>();
                    if (camFollow != null) camFollow.IsTitleCameraActive = false;
                }
            }
        }

        private void SelectStartCharacterType(PlayerCharacterType characterType)
        {
            _pendingStartCharacterType = TeksCharacterPresets.FromIndex((int)characterType);
            var preset = TeksCharacterPresets.GetPreset(_pendingStartCharacterType);

            if (_startPreviewPortrait != null)
            {
                _startPreviewPortrait.sprite = CharacterResourceGenerator.GetCharacterPortraitSprite(_pendingStartCharacterType);
            }
            if (_startCharacterDescText != null)
            {
                _startCharacterDescText.text = $"<color=#FFD94A>{preset.DisplayName.ToUpper()}</color>\n<size=12><color=#B8D8FF>{preset.Subtitle}</color></size>";
            }
            if (_startAvatarFrameOutline != null)
            {
                _startAvatarFrameOutline.effectColor = preset.AccentColor;
            }

            for (int i = 0; i < TeksCharacterPresets.Count; i++)
            {
                var p = TeksCharacterPresets.All[i];
                bool selected = p.Type == _pendingStartCharacterType;
                if (_startCharacterBtnImgs[i] != null)
                {
                    _startCharacterBtnImgs[i].color = selected
                        ? Color.Lerp(new Color(0.14f, 0.17f, 0.24f), p.AccentColor, 0.45f)
                        : new Color(0.14f, 0.17f, 0.24f);
                }
                if (_startCharacterBtnOutlines[i] != null)
                {
                    _startCharacterBtnOutlines[i].effectColor = selected ? new Color(0.95f, 0.78f, 0.26f) : new Color(0.26f, 0.32f, 0.42f);
                    float d = selected ? 2.2f : 1.2f;
                    _startCharacterBtnOutlines[i].effectDistance = new Vector2(d, d);
                }
            }

            PlayerInventory.Instance?.SetCharacterType(_pendingStartCharacterType);
            RefreshTitlePlayerStrip();
        }

        private void OnStartPlayClicked()
        {
            string nick = _nicknameInput != null
                ? _nicknameInput.text
                : (PlayerInventory.Instance != null ? PlayerInventory.Instance.PlayerNickname : "TeksMaster");
            PlayerInventory.Instance?.StartGameWithProfile(nick, _pendingStartCharacterType);

            _openedSubModalFromStartScreen = false;
            if (_startScreenRoot != null) _startScreenRoot.SetActive(false);
            if (Camera.main != null)
            {
                var camFollow = Camera.main.GetComponent<CameraFollowController>();
                if (camFollow != null) camFollow.IsTitleCameraActive = false;
            }
            SyncPlayerMovementLock();

            string finalNick = PlayerInventory.Instance != null ? PlayerInventory.Instance.PlayerNickname : "TeksMaster";
            ShowToast($"Maligayang pagdating, {finalNick}! Challenge Dodong & Mark or visit Aling Nena's Store!");
            RefreshAllUI();
        }

        private void OnExitGameClicked()
        {
            if (_exitConfirmModal != null)
            {
                _exitConfirmModal.transform.SetAsLastSibling();
                if (_toastPanel != null) _toastPanel.transform.SetAsLastSibling();
                _exitConfirmModal.SetActive(true);
                SyncPlayerMovementLock();
                return;
            }
            ConfirmExitGame();
        }

        private void ConfirmExitGame()
        {
            PlayerInventory.Instance?.SaveToDisk();
            Application.Quit();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }

        // =====================================================================
        // 2. IN-GAME HUD CURRENT MISSION TRACKER
        // =====================================================================

        private void CreateCurrentMissionTrackerHud()
        {
            var panel = CreateRoundedPanel("CurrentMissionTrackerHUD", _canvas.transform, new Color(0.07f, 0.11f, 0.19f, 0.94f), new Vector2(436f, 124f));
            panel.anchorMin = new Vector2(0f, 1f);
            panel.anchorMax = new Vector2(0f, 1f);
            panel.pivot = new Vector2(0f, 1f);
            panel.anchoredPosition = new Vector2(22f, -214f);
            AddOutline(panel.gameObject, new Color(0.92f, 0.72f, 0.20f), 1.6f);
            _missionTrackerOutline = panel.GetComponent<Outline>();
            _missionTrackerPanel = panel.gameObject;

            var btn = panel.gameObject.AddComponent<Button>();
            ApplyButtonTint(btn, new Color(0.07f, 0.11f, 0.19f, 0.94f));
            btn.onClick.AddListener(ToggleQuestsModal);

            // Left vertical category accent bar
            var accentRt = CreateRoundedPanel("TrackerAccentBar", panel, new Color(0.96f, 0.68f, 0.18f), Vector2.zero);
            accentRt.anchorMin = new Vector2(0f, 0f);
            accentRt.anchorMax = new Vector2(0f, 1f);
            accentRt.offsetMin = new Vector2(4f, 8f);
            accentRt.offsetMax = new Vector2(9f, -8f);
            _missionTrackerAccentBar = accentRt.GetComponent<Image>();
            _missionTrackerAccentBar.raycastTarget = false;

            // Band 1 Left: Category badge pill
            var catPill = CreateRoundedPanel("TrackerCategoryPill", panel, new Color(0.42f, 0.26f, 0.08f), new Vector2(132f, 22f));
            catPill.anchorMin = new Vector2(0f, 1f);
            catPill.anchorMax = new Vector2(0f, 1f);
            catPill.pivot = new Vector2(0f, 1f);
            catPill.anchoredPosition = new Vector2(18f, -10f);
            _missionTrackerCategoryBg = catPill.GetComponent<Image>();
            _missionTrackerCategoryBg.raycastTarget = false;
            _missionTrackerCategoryText = CreateText("CategoryTxt", catPill, "MAIN STORY", 11, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            StretchFull(_missionTrackerCategoryText.rectTransform, 2f);

            // Band 1 Right: Progress / Ready status badge
            var statusPill = CreateRoundedPanel("TrackerStatusPill", panel, new Color(0.14f, 0.20f, 0.32f), new Vector2(134f, 22f));
            statusPill.anchorMin = new Vector2(1f, 1f);
            statusPill.anchorMax = new Vector2(1f, 1f);
            statusPill.pivot = new Vector2(1f, 1f);
            statusPill.anchoredPosition = new Vector2(-14f, -10f);
            _missionTrackerStatusPillBg = statusPill.GetComponent<Image>();
            _missionTrackerStatusPillBg.raycastTarget = false;
            _missionTrackerStatusText = CreateText("StatusTxt", statusPill, "0 / 1  •  [Q]", 11, FontStyle.Bold, new Color(0.90f, 0.96f, 1.0f), TextAnchor.MiddleCenter);
            StretchFull(_missionTrackerStatusText.rectTransform, 2f);

            // Band 2: Quest title (generous separation below pills)
            _missionTrackerHeaderText = CreateText("TrackerHeader", panel, "First Barangay Win", 15, FontStyle.Bold, new Color(1.0f, 0.90f, 0.36f), TextAnchor.MiddleLeft);
            _missionTrackerHeaderText.resizeTextForBestFit = true;
            _missionTrackerHeaderText.resizeTextMinSize = 12;
            _missionTrackerHeaderText.resizeTextMaxSize = 15;
            _missionTrackerHeaderText.verticalOverflow = VerticalWrapMode.Truncate;
            _missionTrackerHeaderText.rectTransform.anchorMin = new Vector2(0f, 1f);
            _missionTrackerHeaderText.rectTransform.anchorMax = new Vector2(1f, 1f);
            _missionTrackerHeaderText.rectTransform.offsetMin = new Vector2(18f, -60f);
            _missionTrackerHeaderText.rectTransform.offsetMax = new Vector2(-14f, -38f);
            AddTextShadow(_missionTrackerHeaderText.gameObject);

            // Band 3: Quest description only (clean vertical spacing)
            _missionTrackerBodyText = CreateText("TrackerBody", panel, "Challenge and defeat Dodong in Player's Neighborhood.", 12, FontStyle.Normal, new Color(0.84f, 0.92f, 1.0f), TextAnchor.UpperLeft);
            _missionTrackerBodyText.lineSpacing = 1.22f;
            _missionTrackerBodyText.verticalOverflow = VerticalWrapMode.Truncate;
            _missionTrackerBodyText.rectTransform.anchorMin = new Vector2(0f, 1f);
            _missionTrackerBodyText.rectTransform.anchorMax = new Vector2(1f, 1f);
            _missionTrackerBodyText.rectTransform.offsetMin = new Vector2(18f, -96f);
            _missionTrackerBodyText.rectTransform.offsetMax = new Vector2(-14f, -64f);

            // Band 4 Left: Progress bar track
            var barBg = CreateRoundedPanel("TrackerBarBg", panel, new Color(0.04f, 0.07f, 0.13f, 0.96f), new Vector2(212f, 10f));
            barBg.anchorMin = new Vector2(0f, 0f);
            barBg.anchorMax = new Vector2(0f, 0f);
            barBg.pivot = new Vector2(0f, 0f);
            barBg.anchoredPosition = new Vector2(18f, 11f);
            barBg.GetComponent<Image>().raycastTarget = false;

            var fillGo = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            fillGo.transform.SetParent(barBg, false);
            var fillRt = fillGo.GetComponent<RectTransform>();
            fillRt.anchorMin = new Vector2(0f, 0f);
            fillRt.anchorMax = new Vector2(0.5f, 1f);
            fillRt.offsetMin = new Vector2(1f, 1f);
            fillRt.offsetMax = new Vector2(-1f, -1f);
            _missionTrackerFillBar = fillGo.GetComponent<Image>();
            _missionTrackerFillBar.color = new Color(0.24f, 0.86f, 0.44f);
            _missionTrackerFillBar.raycastTarget = false;

            // Band 4 Right: Dedicated Rewards callout (Coin/Gem Icon Chips + Fallback Text)
            _missionTrackerRewardText = CreateText("TrackerReward", panel, "+100 Coins  +5 Gems", 12, FontStyle.Bold, new Color(1.0f, 0.86f, 0.34f), TextAnchor.MiddleRight);
            _missionTrackerRewardText.resizeTextForBestFit = true;
            _missionTrackerRewardText.resizeTextMinSize = 10;
            _missionTrackerRewardText.resizeTextMaxSize = 12;
            _missionTrackerRewardText.rectTransform.anchorMin = new Vector2(0f, 0f);
            _missionTrackerRewardText.rectTransform.anchorMax = new Vector2(1f, 0f);
            _missionTrackerRewardText.rectTransform.offsetMin = new Vector2(238f, 6f);
            _missionTrackerRewardText.rectTransform.offsetMax = new Vector2(-14f, 26f);

            var rewardRowGo = new GameObject("TrackerRewardRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            rewardRowGo.transform.SetParent(panel, false);
            var rewardRowRt = rewardRowGo.GetComponent<RectTransform>();
            rewardRowRt.anchorMin = new Vector2(1f, 0f);
            rewardRowRt.anchorMax = new Vector2(1f, 0f);
            rewardRowRt.pivot = new Vector2(1f, 0f);
            rewardRowRt.anchoredPosition = new Vector2(-14f, 6f);
            rewardRowRt.sizeDelta = new Vector2(186f, 21f);
            var rwHlg = rewardRowGo.GetComponent<HorizontalLayoutGroup>();
            rwHlg.spacing = 6f;
            rwHlg.childAlignment = TextAnchor.MiddleRight;
            rwHlg.childControlWidth = false;
            rwHlg.childControlHeight = false;
            rwHlg.childForceExpandWidth = false;
            rwHlg.childForceExpandHeight = false;
            _missionTrackerRewardRow = rewardRowGo;

            var trCoin = CreateSingleCurrencyChip(
                "TrackerCoinChip",
                rewardRowGo.transform,
                "coin",
                "+100",
                new Color(0.15f, 0.11f, 0.04f, 0.96f),
                new Color(0.98f, 0.78f, 0.22f),
                new Color(1.0f, 0.90f, 0.36f),
                new Vector2(88f, 20f),
                11,
                14f,
                out _missionTrackerCoinText
            );
            _missionTrackerCoinChip = trCoin.gameObject;

            var trGem = CreateSingleCurrencyChip(
                "TrackerGemChip",
                rewardRowGo.transform,
                "gem",
                "+5",
                new Color(0.05f, 0.13f, 0.21f, 0.96f),
                new Color(0.32f, 0.86f, 1.0f),
                new Color(0.46f, 0.96f, 1.0f),
                new Vector2(74f, 20f),
                11,
                14f,
                out _missionTrackerGemText
            );
            _missionTrackerGemChip = trGem.gameObject;
            _missionTrackerRewardText.gameObject.SetActive(false);
        }

        private void RefreshMissionTrackerHud()
        {
            var inv = PlayerInventory.Instance;
            if (inv == null || _missionTrackerHeaderText == null || _missionTrackerBodyText == null) return;

            var q = inv.GetActiveTrackerMission();
            if (q == null)
            {
                Color doneCol = new Color(0.24f, 0.86f, 0.46f);
                if (_missionTrackerOutline != null) _missionTrackerOutline.effectColor = doneCol;
                if (_missionTrackerAccentBar != null) _missionTrackerAccentBar.color = doneCol;
                if (_missionTrackerCategoryBg != null) _missionTrackerCategoryBg.color = new Color(0.14f, 0.44f, 0.24f);
                if (_missionTrackerCategoryText != null) _missionTrackerCategoryText.text = "BARANGAY LOG";
                if (_missionTrackerStatusPillBg != null) _missionTrackerStatusPillBg.color = new Color(0.14f, 0.46f, 0.26f);
                if (_missionTrackerStatusText != null) _missionTrackerStatusText.text = "COMPLETE ✓";

                _missionTrackerHeaderText.text = "ALL MISSIONS COMPLETE!";
                _missionTrackerHeaderText.color = new Color(0.42f, 0.98f, 0.56f);
                _missionTrackerBodyText.text = "You have completed every Barangay mission and achievement!";
                if (_missionTrackerRewardRow != null) _missionTrackerRewardRow.SetActive(false);
                if (_missionTrackerRewardText != null)
                {
                    _missionTrackerRewardText.gameObject.SetActive(true);
                    _missionTrackerRewardText.text = "VIEW LOG [Q]";
                }

                if (_missionTrackerFillBar != null)
                {
                    _missionTrackerFillBar.rectTransform.anchorMax = new Vector2(1f, 1f);
                    _missionTrackerFillBar.color = doneCol;
                }
                return;
            }

            string catName = GetMissionCategoryShortName(q.Category);
            Color catCol = GetMissionCategoryColor(q.Category);
            bool readyToClaim = q.IsCompleted && !q.IsClaimed;
            int claimableTotal = inv.GetUnclaimedCompletedQuestCount();

            if (readyToClaim)
            {
                Color readyCol = new Color(1.0f, 0.84f, 0.22f);
                if (_missionTrackerOutline != null) _missionTrackerOutline.effectColor = readyCol;
                if (_missionTrackerAccentBar != null) _missionTrackerAccentBar.color = readyCol;
                if (_missionTrackerCategoryBg != null) _missionTrackerCategoryBg.color = new Color(0.16f, 0.54f, 0.26f);
                if (_missionTrackerCategoryText != null) _missionTrackerCategoryText.text = $"{catName} ✓";
                if (_missionTrackerStatusPillBg != null) _missionTrackerStatusPillBg.color = new Color(0.76f, 0.48f, 0.08f);
                if (_missionTrackerStatusText != null) _missionTrackerStatusText.text = $"CLAIM NOW! ({claimableTotal})";

                _missionTrackerHeaderText.text = q.Title;
                _missionTrackerHeaderText.color = readyCol;
            }
            else
            {
                if (_missionTrackerOutline != null) _missionTrackerOutline.effectColor = catCol;
                if (_missionTrackerAccentBar != null) _missionTrackerAccentBar.color = catCol;
                if (_missionTrackerCategoryBg != null) _missionTrackerCategoryBg.color = Color.Lerp(catCol, Color.black, 0.42f);
                if (_missionTrackerCategoryText != null) _missionTrackerCategoryText.text = catName;
                if (_missionTrackerStatusPillBg != null) _missionTrackerStatusPillBg.color = new Color(0.14f, 0.20f, 0.32f);
                if (_missionTrackerStatusText != null) _missionTrackerStatusText.text = $"{q.CurrentProgress} / {q.TargetCount}  •  [Q]";

                _missionTrackerHeaderText.text = q.Title;
                _missionTrackerHeaderText.color = Color.white;
            }

            _missionTrackerBodyText.text = q.Description;
            bool hasCoinsOrGems = q.CoinReward > 0 || q.GemReward > 0;
            if (_missionTrackerRewardRow != null)
            {
                _missionTrackerRewardRow.SetActive(hasCoinsOrGems);
                if (_missionTrackerCoinChip != null)
                {
                    _missionTrackerCoinChip.SetActive(q.CoinReward > 0);
                    if (_missionTrackerCoinText != null) _missionTrackerCoinText.text = $"+{q.CoinReward:N0}";
                }
                if (_missionTrackerGemChip != null)
                {
                    _missionTrackerGemChip.SetActive(q.GemReward > 0);
                    if (_missionTrackerGemText != null) _missionTrackerGemText.text = $"+{q.GemReward:N0}";
                }
            }
            if (_missionTrackerRewardText != null)
            {
                _missionTrackerRewardText.gameObject.SetActive(!hasCoinsOrGems);
                if (!hasCoinsOrGems)
                {
                    _missionTrackerRewardText.text = FormatQuestRewardSummary(q);
                }
            }

            if (_missionTrackerFillBar != null)
            {
                float ratio = Mathf.Clamp01((float)q.CurrentProgress / Mathf.Max(1, q.TargetCount));
                _missionTrackerFillBar.rectTransform.anchorMax = new Vector2(Mathf.Max(0.04f, ratio), 1f);
                _missionTrackerFillBar.color = readyToClaim ? new Color(1.0f, 0.84f, 0.22f) : new Color(0.24f, 0.84f, 0.46f);
            }
        }

        // =====================================================================
        // 3. CATEGORIZED MISSIONS & ACHIEVEMENTS MODAL ([Q])
        // =====================================================================

        private void CreateQuestsModal()
        {
            _questsModal = CreateModalBackdrop("QuestsModal", new Vector2(940f, 640f), out RectTransform window);

            var header = CreateText("QuestsHeader", window, "BARANGAY MISSIONS & ACHIEVEMENTS [Q]", 24, FontStyle.Bold, new Color(1.0f, 0.85f, 0.28f), TextAnchor.MiddleLeft);
            header.resizeTextForBestFit = true;
            header.resizeTextMinSize = 18;
            header.resizeTextMaxSize = 24;
            header.rectTransform.anchorMin = new Vector2(0f, 1f);
            header.rectTransform.anchorMax = new Vector2(0.56f, 1f);
            header.rectTransform.offsetMin = new Vector2(26f, -54f);
            header.rectTransform.offsetMax = new Vector2(0f, -12f);

            _questsCurrencyPair = CreateCurrencyPillPair(
                "QuestsCurrency",
                window,
                new Vector2(332f, 34f),
                14,
                18f,
                showUnitLabels: true
            );
            _questsCurrencyPair.Root.anchorMin = new Vector2(1f, 1f);
            _questsCurrencyPair.Root.anchorMax = new Vector2(1f, 1f);
            _questsCurrencyPair.Root.pivot = new Vector2(1f, 1f);
            _questsCurrencyPair.Root.anchoredPosition = new Vector2(-74f, -16f);

            var closeBtn = CreateButton("CloseQuestsBtn", window, "X", new Color(0.84f, 0.20f, 0.20f), 18, CloseAllModals);
            var closeRt = closeBtn.GetComponent<RectTransform>();
            closeRt.anchorMin = new Vector2(1f, 1f);
            closeRt.anchorMax = new Vector2(1f, 1f);
            closeRt.anchoredPosition = new Vector2(-34f, -34f);
            closeRt.sizeDelta = new Vector2(40f, 40f);

            // 6 Category Filter Tabs: ALL, STORY, DAILY, COLLECTION, EXPLORATION, ACHIEVEMENTS
            string[] tabLabels = { "ALL", "MAIN STORY", "DAILY", "COLLECTION", "EXPLORATION", "ACHIEVEMENTS" };
            for (int i = 0; i < 6; i++)
            {
                int capturedTab = i;
                var tabBtn = CreateButton("MissionTab_" + i, window, tabLabels[i], new Color(0.18f, 0.26f, 0.38f), 13, () =>
                {
                    _activeMissionTabIndex = capturedTab;
                    PopulateQuestsModal();
                });
                var tRt = tabBtn.GetComponent<RectTransform>();
                tRt.anchorMin = new Vector2(0f, 1f);
                tRt.anchorMax = new Vector2(0f, 1f);
                tRt.anchoredPosition = new Vector2(96f + i * 149f, -82f);
                tRt.sizeDelta = new Vector2(141f, 34f);
                _missionTabImages[i] = tabBtn.GetComponent<Image>();
                _missionTabTexts[i] = tabBtn.GetComponentInChildren<Text>();
            }

            var scroll = CreateScrollView("QuestsScrollView", window, new Vector2(24f, 22f), new Vector2(-24f, -110f), out _questsListContent);
            var vlg = _questsListContent.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = 12f;
            vlg.padding = new RectOffset(10, 10, 10, 10);
            vlg.childControlWidth = true;
            vlg.childControlHeight = false;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            var fitter = _questsListContent.gameObject.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            _questsModal.SetActive(false);
        }

        private void ToggleQuestsModal()
        {
            if (TeksMatchManager.Instance != null && TeksMatchManager.Instance.State != MatchState.Idle) return;
            bool next = _questsModal != null && !_questsModal.activeSelf;
            CloseAllModals();
            if (next)
            {
                PopulateQuestsModal();
                _questsModal.SetActive(true);
                SyncPlayerMovementLock();
            }
        }

        private void PopulateQuestsModal()
        {
            var inv = PlayerInventory.Instance;
            if (inv == null || _questsListContent == null) return;

            UpdateCurrencyPillPair(_questsCurrencyPair, inv.Coins, inv.Gems, true);

            string[] baseLabels = { "ALL", "MAIN STORY", "DAILY", "COLLECTION", "EXPLORATION", "ACHIEVEMENTS" };
            MissionCategory[] tabCats =
            {
                MissionCategory.MainStory,
                MissionCategory.MainStory,
                MissionCategory.Daily,
                MissionCategory.Collection,
                MissionCategory.Exploration,
                MissionCategory.Achievement
            };

            for (int i = 0; i < 6; i++)
            {
                int claimCount = i == 0 ? inv.GetUnclaimedCompletedQuestCount() : inv.GetUnclaimedCompletedQuestCount(tabCats[i]);
                if (_missionTabTexts[i] != null)
                {
                    _missionTabTexts[i].text = claimCount > 0 ? $"{baseLabels[i]} ({claimCount}!)" : baseLabels[i];
                }
                if (_missionTabImages[i] != null)
                {
                    bool active = _activeMissionTabIndex == i;
                    _missionTabImages[i].color = active ? new Color(0.86f, 0.52f, 0.12f) : new Color(0.16f, 0.22f, 0.34f);
                }
            }

            for (int i = _questsListContent.childCount - 1; i >= 0; i--)
            {
                Destroy(_questsListContent.GetChild(i).gameObject);
            }

            IReadOnlyList<BarangayQuest> quests = _activeMissionTabIndex == 0
                ? (IReadOnlyList<BarangayQuest>)inv.Quests
                : inv.GetQuestsByCategory(tabCats[_activeMissionTabIndex]);

            for (int i = 0; i < quests.Count; i++)
            {
                var q = quests[i];
                if (q == null) continue;

                bool canClaim = q.IsCompleted && !q.IsClaimed;
                Color rowBg = q.IsClaimed
                    ? new Color(0.10f, 0.14f, 0.21f, 0.92f)
                    : (canClaim ? new Color(0.15f, 0.26f, 0.20f, 1f) : new Color(0.13f, 0.18f, 0.28f, 1f));
                Color borderCol = canClaim
                    ? new Color(1.0f, 0.84f, 0.22f)
                    : (q.IsClaimed ? new Color(0.24f, 0.30f, 0.40f) : GetMissionCategoryColor(q.Category));

                var row = CreateRoundedPanel("QuestRow_" + q.Id, _questsListContent, rowBg, new Vector2(860f, 108f));
                var le = row.gameObject.AddComponent<LayoutElement>();
                le.preferredHeight = 108f;
                AddOutline(row.gameObject, borderCol, canClaim ? 2.5f : 1.5f);

                var rowAccent = CreateRoundedPanel("RowAccent", row, borderCol, Vector2.zero);
                rowAccent.anchorMin = new Vector2(0f, 0f);
                rowAccent.anchorMax = new Vector2(0f, 1f);
                rowAccent.offsetMin = new Vector2(4f, 8f);
                rowAccent.offsetMax = new Vector2(9f, -8f);
                rowAccent.GetComponent<Image>().raycastTarget = false;

                string catTag = GetMissionCategoryShortName(q.Category);
                string dailyTag = q.IsDaily ? " • DAILY RESET" : string.Empty;
                var titleTxt = CreateText(
                    "Title",
                    row,
                    $"[{catTag}{dailyTag}]  {q.Title}",
                    16,
                    FontStyle.Bold,
                    canClaim ? new Color(1.0f, 0.92f, 0.38f) : Color.white,
                    TextAnchor.MiddleLeft
                );
                titleTxt.rectTransform.anchorMin = new Vector2(0f, 1f);
                titleTxt.rectTransform.anchorMax = new Vector2(0.74f, 1f);
                titleTxt.rectTransform.offsetMin = new Vector2(20f, -34f);
                titleTxt.rectTransform.offsetMax = new Vector2(-10f, -8f);

                var descTxt = CreateText(
                    "Desc",
                    row,
                    $"{q.Description}   •   Progress: {q.CurrentProgress} / {q.TargetCount}",
                    13,
                    FontStyle.Normal,
                    new Color(0.84f, 0.92f, 1.0f),
                    TextAnchor.MiddleLeft
                );
                descTxt.resizeTextForBestFit = true;
                descTxt.resizeTextMinSize = 11;
                descTxt.resizeTextMaxSize = 13;
                descTxt.verticalOverflow = VerticalWrapMode.Truncate;
                descTxt.rectTransform.anchorMin = new Vector2(0f, 0f);
                descTxt.rectTransform.anchorMax = new Vector2(0.74f, 1f);
                descTxt.rectTransform.offsetMin = new Vector2(20f, 38f);
                descTxt.rectTransform.offsetMax = new Vector2(-10f, -38f);

                var rewardsRow = new GameObject("RewardsRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
                rewardsRow.transform.SetParent(row, false);
                var rwRt = rewardsRow.GetComponent<RectTransform>();
                rwRt.anchorMin = new Vector2(0f, 0f);
                rwRt.anchorMax = new Vector2(0.74f, 0f);
                rwRt.offsetMin = new Vector2(20f, 9f);
                rwRt.offsetMax = new Vector2(-10f, 34f);
                var rwHlg = rewardsRow.GetComponent<HorizontalLayoutGroup>();
                rwHlg.spacing = 8f;
                rwHlg.childAlignment = TextAnchor.MiddleLeft;
                rwHlg.childControlWidth = false;
                rwHlg.childControlHeight = false;
                rwHlg.childForceExpandWidth = false;
                rwHlg.childForceExpandHeight = false;

                var rwLbl = CreateText("RewardLbl", rewardsRow.transform, "REWARD:", 11, FontStyle.Bold, new Color(0.76f, 0.84f, 0.96f), TextAnchor.MiddleLeft);
                var rwLblLe = rwLbl.gameObject.AddComponent<LayoutElement>();
                rwLblLe.preferredWidth = 58f;
                rwLblLe.preferredHeight = 24f;

                if (q.CoinReward > 0)
                {
                    CreateSingleCurrencyChip(
                        "CoinRewardChip",
                        rewardsRow.transform,
                        "coin",
                        $"+{q.CoinReward:N0} COINS",
                        new Color(0.15f, 0.11f, 0.04f, 0.96f),
                        new Color(0.98f, 0.78f, 0.22f),
                        new Color(1.0f, 0.90f, 0.36f),
                        new Vector2(120f, 24f),
                        12,
                        15f,
                        out _
                    );
                }
                if (q.GemReward > 0)
                {
                    CreateSingleCurrencyChip(
                        "GemRewardChip",
                        rewardsRow.transform,
                        "gem",
                        $"+{q.GemReward:N0} GEMS",
                        new Color(0.05f, 0.13f, 0.21f, 0.96f),
                        new Color(0.32f, 0.86f, 1.0f),
                        new Color(0.46f, 0.96f, 1.0f),
                        new Vector2(102f, 24f),
                        12,
                        15f,
                        out _
                    );
                }
                if (q.HasPackReward)
                {
                    CreateSingleCurrencyChip(
                        "PackRewardChip",
                        rewardsRow.transform,
                        "star",
                        $"+{q.PackRewardType.ToString().ToUpper()} PACK",
                        new Color(0.16f, 0.10f, 0.24f, 0.96f),
                        new Color(0.74f, 0.44f, 0.98f),
                        new Color(0.90f, 0.78f, 1.0f),
                        new Vector2(138f, 24f),
                        11,
                        14f,
                        out _
                    );
                }
                if (!string.IsNullOrEmpty(q.SpecialCardRewardId))
                {
                    var cDef = TeksDatabase.GetCard(q.SpecialCardRewardId);
                    string cLabel = cDef != null ? $"+{cDef.Name.ToUpper()} CARD" : "+SPECIAL CARD";
                    var cardPill = CreateRoundedPanel("CardRewardChip", rewardsRow.transform, new Color(0.12f, 0.20f, 0.16f, 0.96f), new Vector2(148f, 24f));
                    AddOutline(cardPill.gameObject, new Color(0.36f, 0.88f, 0.56f), 1.2f);
                    var cardLe = cardPill.gameObject.AddComponent<LayoutElement>();
                    cardLe.preferredWidth = 148f;
                    cardLe.preferredHeight = 24f;
                    var cpTxt = CreateText("Txt", cardPill, cLabel, 11, FontStyle.Bold, new Color(0.68f, 1.0f, 0.78f), TextAnchor.MiddleCenter);
                    cpTxt.resizeTextForBestFit = true;
                    cpTxt.resizeTextMinSize = 9;
                    cpTxt.resizeTextMaxSize = 11;
                    StretchFull(cpTxt.rectTransform, 4f);
                }

                string capturedId = q.Id;
                string btnLbl = q.IsClaimed ? "CLAIMED ✓" : (canClaim ? "CLAIM REWARD!" : $"{q.CurrentProgress} / {q.TargetCount}");
                Color btnCol = q.IsClaimed
                    ? new Color(0.22f, 0.26f, 0.32f)
                    : (canClaim ? new Color(0.18f, 0.76f, 0.34f) : new Color(0.26f, 0.32f, 0.44f));

                var claimBtn = CreateButton("ClaimBtn", row, btnLbl, btnCol, 14, () =>
                {
                    if (inv.TryClaimQuestById(capturedId, out string msg, out List<TeksCardDefinition> grantedCards))
                    {
                        TeksAudioManager.Instance?.PlayCoinClink();
                        if (grantedCards != null && grantedCards.Count > 0)
                        {
                            TeksAudioManager.Instance?.PlayPackOpen();
                        }
                        ShowToast(msg);
                        PopulateQuestsModal();
                        RefreshMissionTrackerHud();
                    }
                    else
                    {
                        ShowToast(msg);
                    }
                });
                var bRt = claimBtn.GetComponent<RectTransform>();
                bRt.anchorMin = new Vector2(1f, 0.5f);
                bRt.anchorMax = new Vector2(1f, 0.5f);
                bRt.anchoredPosition = new Vector2(-102f, 0f);
                bRt.sizeDelta = new Vector2(174f, 46f);
                claimBtn.interactable = canClaim;
            }
        }

        private static string GetMissionCategoryShortName(MissionCategory cat)
        {
            switch (cat)
            {
                case MissionCategory.MainStory: return "MAIN STORY";
                case MissionCategory.Daily: return "DAILY";
                case MissionCategory.Collection: return "COLLECTION";
                case MissionCategory.Exploration: return "EXPLORATION";
                case MissionCategory.Achievement: return "ACHIEVEMENT";
                default: return "MISSION";
            }
        }

        private static Color GetMissionCategoryColor(MissionCategory cat)
        {
            switch (cat)
            {
                case MissionCategory.MainStory: return new Color(0.96f, 0.68f, 0.18f);
                case MissionCategory.Daily: return new Color(0.28f, 0.78f, 0.96f);
                case MissionCategory.Collection: return new Color(0.68f, 0.36f, 0.94f);
                case MissionCategory.Exploration: return new Color(0.28f, 0.88f, 0.52f);
                case MissionCategory.Achievement: return new Color(0.96f, 0.38f, 0.42f);
                default: return new Color(0.36f, 0.48f, 0.64f);
            }
        }

        private static string FormatQuestRewardSummary(BarangayQuest q)
        {
            if (q == null) return string.Empty;
            var parts = new List<string>();
            if (q.CoinReward > 0) parts.Add($"+{q.CoinReward} Coins");
            if (q.GemReward > 0) parts.Add($"+{q.GemReward} Gems");
            if (q.HasPackReward) parts.Add($"+{q.PackRewardType} Pack");
            if (!string.IsNullOrEmpty(q.SpecialCardRewardId))
            {
                var cDef = TeksDatabase.GetCard(q.SpecialCardRewardId);
                parts.Add(cDef != null ? $"+{cDef.Name} Card" : "+Special Card");
            }
            return parts.Count > 0 ? string.Join("  ", parts) : "+Reward";
        }

        // =====================================================================
        // 4. DEDICATED CHAMPIONSHIP TOURNAMENT MODAL ([G])
        // =====================================================================

        private void CreateModesModal()
        {
            _modesModal = CreateModalBackdrop("TournamentModal", new Vector2(980f, 680f), out RectTransform window);
            AddOutline(window.gameObject, new Color(0.96f, 0.76f, 0.22f), 2.5f);

            var trophyIcon = CreateImage("TourneyHeaderTrophy", window, CardArtGenerator.GetUIIconSprite("trophy"));
            trophyIcon.preserveAspect = true;
            trophyIcon.rectTransform.anchorMin = new Vector2(0f, 1f);
            trophyIcon.rectTransform.anchorMax = new Vector2(0f, 1f);
            trophyIcon.rectTransform.anchoredPosition = new Vector2(38f, -34f);
            trophyIcon.rectTransform.sizeDelta = new Vector2(30f, 30f);

            var header = CreateText("ModesHeader", window, "BARANGAY TOURNAMENT [G]", 25, FontStyle.Bold, new Color(1.0f, 0.86f, 0.26f), TextAnchor.MiddleLeft);
            header.resizeTextForBestFit = true;
            header.resizeTextMinSize = 18;
            header.resizeTextMaxSize = 25;
            header.rectTransform.anchorMin = new Vector2(0f, 1f);
            header.rectTransform.anchorMax = new Vector2(0.52f, 1f);
            header.rectTransform.offsetMin = new Vector2(62f, -56f);
            header.rectTransform.offsetMax = new Vector2(0f, -12f);
            AddTextShadow(header.gameObject);

            _modesCurrencyPair = CreateCurrencyPillPair(
                "TournamentHeaderCurrency",
                window,
                new Vector2(340f, 36f),
                14,
                19f,
                showUnitLabels: true
            );
            _modesCurrencyPair.Root.anchorMin = new Vector2(1f, 1f);
            _modesCurrencyPair.Root.anchorMax = new Vector2(1f, 1f);
            _modesCurrencyPair.Root.pivot = new Vector2(1f, 1f);
            _modesCurrencyPair.Root.anchoredPosition = new Vector2(-74f, -16f);

            var closeBtn = CreateButton("CloseModesBtn", window, "X", new Color(0.84f, 0.20f, 0.20f), 18, CloseAllModals);
            var closeRt = closeBtn.GetComponent<RectTransform>();
            closeRt.anchorMin = new Vector2(1f, 1f);
            closeRt.anchorMax = new Vector2(1f, 1f);
            closeRt.anchoredPosition = new Vector2(-34f, -34f);
            closeRt.sizeDelta = new Vector2(40f, 40f);

            // Championship Hero Banner Section
            var heroGo = new GameObject("TournamentHeroContainer", typeof(RectTransform));
            heroGo.transform.SetParent(window, false);
            var heroRt = heroGo.GetComponent<RectTransform>();
            heroRt.anchorMin = new Vector2(0f, 1f);
            heroRt.anchorMax = new Vector2(1f, 1f);
            heroRt.offsetMin = new Vector2(24f, -198f);
            heroRt.offsetMax = new Vector2(-24f, -66f);
            _modesHeroContainer = heroGo.transform;

            // 3-Stage Bracket Progress Stepper
            var stepperGo = new GameObject("TournamentStepperRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            stepperGo.transform.SetParent(window, false);
            var stepRt = stepperGo.GetComponent<RectTransform>();
            stepRt.anchorMin = new Vector2(0f, 1f);
            stepRt.anchorMax = new Vector2(1f, 1f);
            stepRt.offsetMin = new Vector2(24f, -242f);
            stepRt.offsetMax = new Vector2(-24f, -208f);
            var stepHlg = stepperGo.GetComponent<HorizontalLayoutGroup>();
            stepHlg.spacing = 6f;
            stepHlg.childAlignment = TextAnchor.MiddleCenter;
            stepHlg.childControlWidth = false;
            stepHlg.childControlHeight = false;
            stepHlg.childForceExpandWidth = false;
            stepHlg.childForceExpandHeight = false;
            _modesStepperRow = stepperGo.transform;

            // 3-Column Championship Bracket Matchup Cards
            var bracketGo = new GameObject("TournamentBracketRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            bracketGo.transform.SetParent(window, false);
            var brRt = bracketGo.GetComponent<RectTransform>();
            brRt.anchorMin = Vector2.zero;
            brRt.anchorMax = Vector2.one;
            brRt.offsetMin = new Vector2(24f, 22f);
            brRt.offsetMax = new Vector2(-24f, -252f);
            var brHlg = bracketGo.GetComponent<HorizontalLayoutGroup>();
            brHlg.spacing = 14f;
            brHlg.childControlWidth = true;
            brHlg.childControlHeight = true;
            brHlg.childForceExpandWidth = true;
            brHlg.childForceExpandHeight = true;
            _modesBracketRow = bracketGo.transform;

            _modesModal.SetActive(false);
        }

        public void ToggleModesModal()
        {
            if (TeksMatchManager.Instance != null && TeksMatchManager.Instance.State != MatchState.Idle) return;
            bool next = _modesModal != null && !_modesModal.activeSelf;
            CloseAllModals();
            if (next)
            {
                PopulateModesModal();
                _modesModal.SetActive(true);
                SyncPlayerMovementLock();
            }
        }

        private void PopulateModesModal()
        {
            if (_modesHeroContainer == null || _modesStepperRow == null || _modesBracketRow == null) return;

            var gm = TeksGameModeManager.Instance;
            var inv = PlayerInventory.Instance;

            if (inv != null)
            {
                UpdateCurrencyPillPair(_modesCurrencyPair, inv.Coins, inv.Gems, true);
            }

            ClearChildren(_modesHeroContainer);
            ClearChildren(_modesStepperRow);
            ClearChildren(_modesBracketRow);

            BuildTournamentHeroBanner(gm, inv);
            BuildTournamentBracketCards(gm);
        }

        private static void ClearChildren(Transform parent)
        {
            if (parent == null) return;
            for (int i = parent.childCount - 1; i >= 0; i--)
            {
                var child = parent.GetChild(i);
                child.gameObject.SetActive(false);
                child.SetParent(null, false);
                Destroy(child.gameObject);
            }
        }

        private void BuildTournamentHeroBanner(TeksGameModeManager gm, PlayerInventory inv)
        {
            int tourneysWon = inv != null ? inv.TournamentsWon : 0;
            int totalRounds = TeksGameModeManager.TournamentRoundCount;
            bool tourneyActive = gm != null && gm.ActiveMode == GameModeType.Tournament && gm.RunState != ModeRunState.Inactive;
            bool hasWaitingRound = tourneyActive && gm.RunState == ModeRunState.AwaitingNextRound;
            bool canAffordEntry = inv == null || inv.Coins >= TeksGameModeManager.TournamentEntryFee;

            var banner = CreateRoundedPanel("TourneyHeroBanner", _modesHeroContainer, new Color(0.14f, 0.11f, 0.06f, 1f), Vector2.zero);
            StretchFull(banner, 0f);
            AddOutline(banner.gameObject, new Color(0.92f, 0.74f, 0.22f), 1.8f);

            // Left: Trophy Medallion + Trophy Count Badge
            var medallion = CreateRoundedPanel("TrophyMedallion", banner, new Color(0.24f, 0.16f, 0.06f, 1f), new Vector2(78f, 78f));
            medallion.anchorMin = new Vector2(0f, 1f);
            medallion.anchorMax = new Vector2(0f, 1f);
            medallion.anchoredPosition = new Vector2(58f, -52f);
            AddOutline(medallion.gameObject, new Color(1.0f, 0.84f, 0.24f), 2f);
            var trophyImg = CreateImage("TrophyImg", medallion, CardArtGenerator.GetUIIconSprite("trophy"));
            trophyImg.preserveAspect = true;
            StretchFull(trophyImg.rectTransform, 10f);

            var trophyCountPill = CreateRoundedPanel("TrophyCountPill", banner, new Color(0.26f, 0.18f, 0.05f, 1f), new Vector2(96f, 24f));
            trophyCountPill.anchorMin = new Vector2(0f, 0f);
            trophyCountPill.anchorMax = new Vector2(0f, 0f);
            trophyCountPill.anchoredPosition = new Vector2(58f, 20f);
            AddOutline(trophyCountPill.gameObject, new Color(0.96f, 0.76f, 0.20f), 1.2f);
            var tcTxt = CreateText("TrophyCountTxt", trophyCountPill, $"CUPS: {tourneysWon}", 12, FontStyle.Bold, new Color(1.0f, 0.90f, 0.42f), TextAnchor.MiddleCenter);
            StretchFull(tcTxt.rectTransform, 2f);

            // Center: Championship Title, Status/Subhead & Prize Pool Icon Chips
            string heroHeading = tourneyActive && gm != null
                ? gm.GetModeStatusBanner()
                : $"BARANGAY {totalRounds}-ROUND CHAMPIONSHIP";
            var titleTxt = CreateText(
                "HeroTitle",
                banner,
                heroHeading,
                20,
                FontStyle.Bold,
                tourneyActive ? new Color(0.46f, 1.0f, 0.64f) : new Color(1.0f, 0.88f, 0.32f),
                TextAnchor.MiddleLeft
            );
            titleTxt.resizeTextForBestFit = true;
            titleTxt.resizeTextMinSize = 14;
            titleTxt.resizeTextMaxSize = 20;
            titleTxt.rectTransform.anchorMin = new Vector2(0f, 1f);
            titleTxt.rectTransform.anchorMax = new Vector2(1f, 1f);
            titleTxt.rectTransform.offsetMin = new Vector2(122f, -38f);
            titleTxt.rectTransform.offsetMax = new Vector2(-264f, -10f);
            AddTextShadow(titleTxt.gameObject);
            _modesActiveStatusText = titleTxt;

            string subMsg = hasWaitingRound
                ? $"Victory secured! Continue to {TeksGameModeManager.GetTournamentRoundName(gm.TournamentCurrentRoundIndex)} in the Tournament Arena!"
                : "Defeat Quarterfinals, Semifinals & Finals back-to-back to win the Championship Prize Pool!";
            var subTxt = CreateText("HeroSub", banner, subMsg, 13, FontStyle.Normal, new Color(0.92f, 0.90f, 0.82f), TextAnchor.MiddleLeft);
            subTxt.resizeTextForBestFit = true;
            subTxt.resizeTextMinSize = 10;
            subTxt.resizeTextMaxSize = 13;
            subTxt.rectTransform.anchorMin = new Vector2(0f, 1f);
            subTxt.rectTransform.anchorMax = new Vector2(1f, 1f);
            subTxt.rectTransform.offsetMin = new Vector2(122f, -66f);
            subTxt.rectTransform.offsetMax = new Vector2(-264f, -38f);

            var prizeRow = new GameObject("PrizePoolRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            prizeRow.transform.SetParent(banner, false);
            var prRt = prizeRow.GetComponent<RectTransform>();
            prRt.anchorMin = new Vector2(0f, 0f);
            prRt.anchorMax = new Vector2(1f, 0f);
            prRt.offsetMin = new Vector2(122f, 14f);
            prRt.offsetMax = new Vector2(-264f, 50f);
            var prHlg = prizeRow.GetComponent<HorizontalLayoutGroup>();
            prHlg.spacing = 10f;
            prHlg.childAlignment = TextAnchor.MiddleLeft;
            prHlg.childControlWidth = false;
            prHlg.childControlHeight = false;
            prHlg.childForceExpandWidth = false;
            prHlg.childForceExpandHeight = false;

            var prizeLbl = CreateText("PrizeLbl", prizeRow.transform, "PRIZE POOL:", 12, FontStyle.Bold, new Color(1.0f, 0.84f, 0.36f), TextAnchor.MiddleLeft);
            var plLe = prizeLbl.gameObject.AddComponent<LayoutElement>();
            plLe.preferredWidth = 84f;
            plLe.preferredHeight = 32f;

            CreateSingleCurrencyChip(
                "PrizeCoins",
                prizeRow.transform,
                "coin",
                $"+{TeksGameModeManager.TournamentTrophyCoins:N0} COINS",
                new Color(0.18f, 0.13f, 0.04f, 0.98f),
                new Color(0.98f, 0.78f, 0.22f),
                new Color(1.0f, 0.90f, 0.36f),
                new Vector2(132f, 32f),
                13,
                18f,
                out _
            );

            CreateSingleCurrencyChip(
                "PrizeGems",
                prizeRow.transform,
                "gem",
                $"+{TeksGameModeManager.TournamentTrophyGems:N0} GEMS",
                new Color(0.05f, 0.14f, 0.24f, 0.98f),
                new Color(0.32f, 0.86f, 1.0f),
                new Color(0.46f, 0.96f, 1.0f),
                new Vector2(114f, 32f),
                13,
                18f,
                out _
            );

            CreateSingleCurrencyChip(
                "PrizeTrophy",
                prizeRow.transform,
                "trophy",
                "+1 TROPHY",
                new Color(0.22f, 0.14f, 0.06f, 0.98f),
                new Color(1.0f, 0.82f, 0.28f),
                new Color(1.0f, 0.92f, 0.56f),
                new Vector2(112f, 32f),
                13,
                18f,
                out _
            );

            // Right Action Deck: Primary Enter / Play Round CTA + Entry Coin Chip (or Leave Tournament button)
            string ctaLabel = hasWaitingRound
                ? $"PLAY ROUND {gm.TournamentCurrentRoundIndex + 1} / {totalRounds}"
                : "ENTER TOURNAMENT";
            Color ctaBg = hasWaitingRound
                ? new Color(0.18f, 0.72f, 0.34f)
                : (canAffordEntry ? new Color(0.88f, 0.56f, 0.10f) : new Color(0.30f, 0.30f, 0.34f));

            var startBtn = CreateButton("StartTourneyBtn", banner, ctaLabel, ctaBg, 16, () =>
            {
                if (gm == null) return;
                if (!hasWaitingRound && inv != null && inv.Coins < TeksGameModeManager.TournamentEntryFee)
                {
                    ShowToast($"Need {TeksGameModeManager.TournamentEntryFee} Barya Coins to enter! (You have {inv.Coins:N0})");
                    return;
                }
                StartGameFromMenuIfNeeded();
                CloseAllModals();
                if (hasWaitingRound)
                {
                    gm.StartNextTournamentRound();
                }
                else if (gm.StartTournament(out string msg))
                {
                    ShowToast(msg);
                }
                else
                {
                    ShowToast(msg);
                }
            });
            var sRt = startBtn.GetComponent<RectTransform>();
            sRt.anchorMin = new Vector2(1f, 1f);
            sRt.anchorMax = new Vector2(1f, 1f);
            sRt.anchoredPosition = new Vector2(-130f, -44f);
            sRt.sizeDelta = new Vector2(226f, 52f);
            ApplyButtonTint(startBtn, ctaBg);
            AddOutline(startBtn.gameObject, hasWaitingRound ? new Color(0.60f, 1.0f, 0.68f) : new Color(1.0f, 0.88f, 0.34f), 1.8f);

            if (tourneyActive)
            {
                var exitBtn = CreateButton("ExitActiveModeBtn", banner, "LEAVE TOURNAMENT", new Color(0.72f, 0.22f, 0.22f), 12, () =>
                {
                    TeksGameModeManager.Instance?.ExitActiveMode(true);
                    ShowToast("Left Tournament bracket and returned to Story exploration.");
                    PopulateModesModal();
                });
                var exRt = exitBtn.GetComponent<RectTransform>();
                exRt.anchorMin = new Vector2(1f, 0f);
                exRt.anchorMax = new Vector2(1f, 0f);
                exRt.anchoredPosition = new Vector2(-130f, 30f);
                exRt.sizeDelta = new Vector2(226f, 32f);
                AddOutline(exitBtn.gameObject, new Color(0.96f, 0.46f, 0.46f), 1.2f);
            }
            else
            {
                var feeChip = CreateSingleCurrencyChip(
                    "EntryFeeChip",
                    banner,
                    "coin",
                    $"ENTRY FEE: {TeksGameModeManager.TournamentEntryFee:N0} COINS",
                    canAffordEntry ? new Color(0.14f, 0.11f, 0.04f, 0.96f) : new Color(0.24f, 0.10f, 0.10f, 0.96f),
                    canAffordEntry ? new Color(0.96f, 0.76f, 0.22f) : new Color(0.92f, 0.36f, 0.36f),
                    canAffordEntry ? new Color(1.0f, 0.90f, 0.40f) : new Color(1.0f, 0.64f, 0.64f),
                    new Vector2(226f, 32f),
                    12,
                    17f,
                    out _
                );
                feeChip.anchorMin = new Vector2(1f, 0f);
                feeChip.anchorMax = new Vector2(1f, 0f);
                feeChip.anchoredPosition = new Vector2(-130f, 30f);
            }
        }

        private void BuildTournamentBracketCards(TeksGameModeManager gm)
        {
            int totalRounds = TeksGameModeManager.TournamentRoundCount;
            IReadOnlyList<NpcOpponent> bracket = (gm != null && gm.TournamentBracket != null && gm.TournamentBracket.Count > 0)
                ? gm.TournamentBracket
                : (gm != null ? gm.PreviewTournamentBracket() : new List<NpcOpponent>());

            bool tourneyActive = gm != null && gm.ActiveMode == GameModeType.Tournament && gm.RunState != ModeRunState.Inactive;
            int currentRound = tourneyActive ? gm.TournamentCurrentRoundIndex : 0;
            int winsCount = tourneyActive ? gm.TournamentWinsCount : 0;

            // Build 3-stage bracket stepper
            for (int i = 0; i < totalRounds; i++)
            {
                bool isCleared = tourneyActive && i < winsCount;
                bool isCurrent = tourneyActive && i == currentRound && gm.RunState != ModeRunState.Victory;
                bool isNextHighlight = isCurrent || (!tourneyActive && i == 0);

                Color pillBg = isCleared
                    ? new Color(0.14f, 0.42f, 0.24f, 1f)
                    : (isNextHighlight ? new Color(0.26f, 0.20f, 0.06f, 1f) : new Color(0.11f, 0.15f, 0.24f, 1f));
                Color pillOutline = isCleared
                    ? new Color(0.32f, 0.92f, 0.52f)
                    : (isNextHighlight ? new Color(1.0f, 0.84f, 0.24f) : new Color(0.28f, 0.40f, 0.58f));

                string stageLabel = $"{i + 1}. {TeksGameModeManager.GetTournamentRoundName(i).ToUpper()}";
                if (isCleared) stageLabel += " ✓";

                var pill = CreateRoundedPanel("Step_" + i, _modesStepperRow, pillBg, new Vector2(276f, 32f));
                AddOutline(pill.gameObject, pillOutline, isNextHighlight ? 1.8f : 1.2f);
                var pTxt = CreateText("StepTxt", pill, stageLabel, 13, FontStyle.Bold, isCleared ? new Color(0.68f, 1.0f, 0.74f) : (isNextHighlight ? new Color(1.0f, 0.90f, 0.40f) : new Color(0.76f, 0.86f, 0.96f)), TextAnchor.MiddleCenter);
                StretchFull(pTxt.rectTransform, 4f);

                if (i < totalRounds - 1)
                {
                    var arrow = CreateText("Arrow_" + i, _modesStepperRow, "-->", 14, FontStyle.Bold, new Color(0.96f, 0.78f, 0.26f), TextAnchor.MiddleCenter);
                    arrow.rectTransform.sizeDelta = new Vector2(36f, 32f);
                }
            }

            if (bracket == null || bracket.Count == 0)
            {
                var emptyBox = CreateRoundedPanel("EmptyBracket", _modesBracketRow, new Color(0.10f, 0.15f, 0.24f, 1f), new Vector2(860f, 200f));
                var emptyTxt = CreateText("EmptyTxt", emptyBox, "Bracket contenders are loading... Enter the Barangay court to seed challengers.", 16, FontStyle.Bold, new Color(0.84f, 0.92f, 1.0f), TextAnchor.MiddleCenter);
                StretchFull(emptyTxt.rectTransform, 20f);
                return;
            }

            int rowCount = Mathf.Min(bracket.Count, totalRounds);
            for (int i = 0; i < rowCount; i++)
            {
                var opp = bracket[i];
                if (opp == null) continue;

                bool isCompleted = tourneyActive && i < winsCount;
                bool isCurrent = tourneyActive && i == currentRound && gm.RunState != ModeRunState.Victory;

                Color diffCol = opp.GetDifficultyColor();
                Color cardBg = isCompleted
                    ? new Color(0.09f, 0.18f, 0.14f, 1f)
                    : (isCurrent ? new Color(0.14f, 0.15f, 0.10f, 1f) : new Color(0.09f, 0.14f, 0.23f, 1f));
                Color cardBorder = isCompleted
                    ? new Color(0.28f, 0.88f, 0.48f)
                    : (isCurrent ? new Color(1.0f, 0.84f, 0.22f) : diffCol);

                var card = CreateRoundedPanel("TourneyRound_" + i, _modesBracketRow, cardBg, new Vector2(300f, 400f));
                AddOutline(card.gameObject, cardBorder, (isCurrent || isCompleted) ? 2.4f : 1.7f);

                // Top Stage Header Band (flush rectangular strip)
                var headerGo = new GameObject("StageHeader", typeof(RectTransform), typeof(Image));
                headerGo.transform.SetParent(card, false);
                var headerRt = headerGo.GetComponent<RectTransform>();
                headerRt.anchorMin = new Vector2(0f, 1f);
                headerRt.anchorMax = new Vector2(1f, 1f);
                headerRt.offsetMin = new Vector2(3f, -44f);
                headerRt.offsetMax = new Vector2(-3f, -3f);
                var headerImg = headerGo.GetComponent<Image>();
                headerImg.sprite = null;
                headerImg.color = Color.Lerp(cardBorder, Color.black, 0.56f);
                headerImg.raycastTarget = false;

                string stageName = TeksGameModeManager.GetTournamentRoundName(i).ToUpper();
                var stageTxt = CreateText("StageTitle", headerRt, $"ROUND {i + 1} • {stageName}", 13, FontStyle.Bold, Color.white, TextAnchor.MiddleLeft);
                stageTxt.resizeTextForBestFit = true;
                stageTxt.resizeTextMinSize = 10;
                stageTxt.resizeTextMaxSize = 13;
                stageTxt.rectTransform.anchorMin = Vector2.zero;
                stageTxt.rectTransform.anchorMax = new Vector2(0.64f, 1f);
                stageTxt.rectTransform.offsetMin = new Vector2(12f, 2f);
                stageTxt.rectTransform.offsetMax = new Vector2(-4f, -2f);
                AddTextShadow(stageTxt.gameObject);

                string statusLabel = isCompleted ? "CLEARED ✓" : (isCurrent ? "UP NEXT" : $"SEED #{i + 1}");
                Color statusCol = isCompleted
                    ? new Color(0.18f, 0.66f, 0.34f)
                    : (isCurrent ? new Color(0.88f, 0.56f, 0.10f) : new Color(0.16f, 0.24f, 0.36f));
                var statusPill = CreateRoundedPanel("StatusPill", headerRt, statusCol, new Vector2(88f, 24f));
                statusPill.anchorMin = new Vector2(1f, 0.5f);
                statusPill.anchorMax = new Vector2(1f, 0.5f);
                statusPill.anchoredPosition = new Vector2(-52f, 0f);
                var stTxt = CreateText("StatusTxt", statusPill, statusLabel, 11, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
                StretchFull(stTxt.rectTransform, 3f);

                // Dual Center Visual Showcase: Opponent Portrait (Left) + Pamato Card Slab (Right)
                var oppAvatarFrame = CreateRoundedPanel("OppAvatarFrame", card, new Color(0.06f, 0.09f, 0.16f, 1f), new Vector2(114f, 114f));
                oppAvatarFrame.anchorMin = new Vector2(0.5f, 1f);
                oppAvatarFrame.anchorMax = new Vector2(0.5f, 1f);
                oppAvatarFrame.anchoredPosition = new Vector2(-68f, -124f);
                AddOutline(oppAvatarFrame.gameObject, diffCol, 2f);
                var oppPortraitImg = CreateImage(
                    "OppPortrait",
                    oppAvatarFrame,
                    CharacterResourceGenerator.GetNpcPortraitSprite(opp.NpcName, opp.Difficulty, opp.IsChampion, opp.CharacterPrefabNumber)
                );
                StretchFull(oppPortraitImg.rectTransform, 5f);

                var vsLbl = CreateText("VsDiv", card, "VS", 14, FontStyle.Bold, new Color(1.0f, 0.84f, 0.32f), TextAnchor.MiddleCenter);
                vsLbl.rectTransform.anchorMin = new Vector2(0.5f, 1f);
                vsLbl.rectTransform.anchorMax = new Vector2(0.5f, 1f);
                vsLbl.rectTransform.anchoredPosition = new Vector2(-4f, -124f);
                vsLbl.rectTransform.sizeDelta = new Vector2(30f, 26f);

                var cardDef = TeksDatabase.GetCard(opp.FavoriteCardId);
                Color rarityCol = cardDef != null ? TeksDatabase.GetRarityColor(cardDef.Rarity) : new Color(0.42f, 0.72f, 1.0f);

                var cardSlab = CreateRoundedPanel("PamatoSlab", card, rarityCol, new Vector2(102f, 144f));
                cardSlab.anchorMin = new Vector2(0.5f, 1f);
                cardSlab.anchorMax = new Vector2(0.5f, 1f);
                cardSlab.anchoredPosition = new Vector2(68f, -124f);
                var innerSlab = CreateRoundedPanel("Inner", cardSlab, new Color(0.06f, 0.09f, 0.15f), Vector2.zero);
                StretchFull(innerSlab, 4f);
                var cardArtImg = CreateImage("Art", innerSlab, cardDef != null ? CardArtGenerator.GetCardPortraitSprite(cardDef, opp.CardStarRank) : null);
                StretchFull(cardArtImg.rectTransform, 2f);
                AttachWagerCardBadges(cardSlab, out Text lvlTxt, out Text starsTxt);
                if (lvlTxt != null) lvlTxt.text = $"Lv.{Mathf.Max(1, opp.CardStarRank)}";
                if (starsTxt != null)
                {
                    int stars = Mathf.Clamp(opp.CardStarRank, 1, 5);
                    starsTxt.text = new string('★', stars) + new string('☆', 5 - stars);
                }

                // Identity & Pamato Metadata
                var oppNameTxt = CreateText("OppName", card, opp.NpcName.ToUpper(), 19, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
                oppNameTxt.resizeTextForBestFit = true;
                oppNameTxt.resizeTextMinSize = 14;
                oppNameTxt.resizeTextMaxSize = 19;
                oppNameTxt.rectTransform.anchorMin = new Vector2(0f, 1f);
                oppNameTxt.rectTransform.anchorMax = new Vector2(1f, 1f);
                oppNameTxt.rectTransform.offsetMin = new Vector2(12f, -240f);
                oppNameTxt.rectTransform.offsetMax = new Vector2(-12f, -208f);
                AddTextShadow(oppNameTxt.gameObject);

                string diffBadgeText = opp.IsChampion
                    ? "BARANGAY CHAMPION"
                    : $"{opp.Difficulty.ToString().ToUpper()} CHALLENGER";
                var diffPill = CreateRoundedPanel("DiffPill", card, Color.Lerp(diffCol, Color.black, 0.62f), new Vector2(198f, 24f));
                diffPill.anchorMin = new Vector2(0.5f, 1f);
                diffPill.anchorMax = new Vector2(0.5f, 1f);
                diffPill.anchoredPosition = new Vector2(0f, -256f);
                AddOutline(diffPill.gameObject, diffCol, 1.2f);
                var diffTxt = CreateText("DiffTxt", diffPill, diffBadgeText, 11, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
                StretchFull(diffTxt.rectTransform, 3f);

                string cardName = cardDef != null ? cardDef.Name.ToUpper() : opp.FavoriteCardId.ToUpper();
                string rarityName = cardDef != null ? TeksDatabase.GetRarityName(cardDef.Rarity) : "Teks";
                var pamatoTxt = CreateText(
                    "PamatoInfo",
                    card,
                    $"Pamato: {cardName}\n[{rarityName}]",
                    13,
                    FontStyle.Bold,
                    rarityCol,
                    TextAnchor.MiddleCenter
                );
                pamatoTxt.lineSpacing = 1.15f;
                pamatoTxt.rectTransform.anchorMin = new Vector2(0f, 1f);
                pamatoTxt.rectTransform.anchorMax = new Vector2(1f, 1f);
                pamatoTxt.rectTransform.offsetMin = new Vector2(12f, -318f);
                pamatoTxt.rectTransform.offsetMax = new Vector2(-12f, -274f);

                // Bottom Recessed Stats & Coin Reward Footer
                var footerDeck = CreateRoundedPanel("FooterDeck", card, new Color(0.05f, 0.08f, 0.14f, 0.96f), Vector2.zero);
                footerDeck.anchorMin = new Vector2(0f, 0f);
                footerDeck.anchorMax = new Vector2(1f, 0f);
                footerDeck.offsetMin = new Vector2(10f, 10f);
                footerDeck.offsetMax = new Vector2(-10f, 76f);
                AddOutline(footerDeck.gameObject, new Color(0.24f, 0.36f, 0.56f), 1.2f);

                int chubPct = Mathf.RoundToInt(opp.GetAiChubProbability() * 100f);
                var oddsTxt = CreateText(
                    "AiOddsTxt",
                    footerDeck,
                    $"AI FRONT ODDS\n{chubPct}% CHUB",
                    12,
                    FontStyle.Bold,
                    new Color(0.84f, 0.92f, 1.0f),
                    TextAnchor.MiddleCenter
                );
                oddsTxt.rectTransform.anchorMin = new Vector2(0f, 0f);
                oddsTxt.rectTransform.anchorMax = new Vector2(0.46f, 1f);
                oddsTxt.rectTransform.offsetMin = new Vector2(6f, 4f);
                oddsTxt.rectTransform.offsetMax = new Vector2(-2f, -4f);

                int matchReward = TeksMatchManager.GetBaseCoinReward(opp);
                var rewardChip = CreateSingleCurrencyChip(
                    "MatchRewardChip",
                    footerDeck,
                    "coin",
                    $"+{matchReward:N0} COINS",
                    new Color(0.16f, 0.12f, 0.04f, 0.98f),
                    new Color(0.98f, 0.78f, 0.22f),
                    new Color(1.0f, 0.90f, 0.36f),
                    new Vector2(138f, 34f),
                    13,
                    18f,
                    out _
                );
                rewardChip.anchorMin = new Vector2(1f, 0.5f);
                rewardChip.anchorMax = new Vector2(1f, 0.5f);
                rewardChip.anchoredPosition = new Vector2(-77f, 0f);
            }
        }

        // =====================================================================
        // 5. PLAYER CHARACTER PROFILE MODAL ([U])
        // =====================================================================

        private void CreateProfileModal()
        {
            _profileModal = CreateModalBackdrop("PlayerProfileModal", new Vector2(920f, 624f), out RectTransform window);

            var header = CreateText("ProfileHeader", window, "PLAYER CHARACTER PROFILE [U]", 25, FontStyle.Bold, new Color(1.0f, 0.85f, 0.28f), TextAnchor.MiddleLeft);
            header.rectTransform.anchorMin = new Vector2(0f, 1f);
            header.rectTransform.anchorMax = new Vector2(0.84f, 1f);
            header.rectTransform.offsetMin = new Vector2(26f, -54f);
            header.rectTransform.offsetMax = new Vector2(0f, -12f);

            var closeBtn = CreateButton("CloseProfileBtn", window, "X", new Color(0.84f, 0.20f, 0.20f), 18, CloseAllModals);
            var closeRt = closeBtn.GetComponent<RectTransform>();
            closeRt.anchorMin = new Vector2(1f, 1f);
            closeRt.anchorMax = new Vector2(1f, 1f);
            closeRt.anchoredPosition = new Vector2(-34f, -34f);
            closeRt.sizeDelta = new Vector2(40f, 40f);

            // --- Left Column: Avatar Portrait, Nickname, Gender Toggle & Barangay Rank Progress ---
            var leftCol = CreateRoundedPanel("ProfileLeftCol", window, new Color(0.10f, 0.15f, 0.24f, 1f), Vector2.zero);
            leftCol.anchorMin = new Vector2(0f, 0f);
            leftCol.anchorMax = new Vector2(0f, 1f);
            leftCol.offsetMin = new Vector2(24f, 22f);
            leftCol.offsetMax = new Vector2(304f, -68f);
            AddOutline(leftCol.gameObject, new Color(0.30f, 0.56f, 0.88f), 1.5f);

            var portraitBox = CreateRoundedPanel("ProfilePortraitBox", leftCol, new Color(0.14f, 0.22f, 0.34f, 1f), new Vector2(168f, 168f));
            portraitBox.anchorMin = new Vector2(0.5f, 1f);
            portraitBox.anchorMax = new Vector2(0.5f, 1f);
            portraitBox.anchoredPosition = new Vector2(0f, -102f);
            AddOutline(portraitBox.gameObject, new Color(1.0f, 0.84f, 0.24f), 2.5f);

            _profileAvatarImg = CreateImage("ProfileAvatarImg", portraitBox, CharacterResourceGenerator.GetCharacterPortraitSprite(PlayerCharacterType.StreetKid));
            StretchFull(_profileAvatarImg.rectTransform, 6f);

            _profileNicknameText = CreateText("ProfileNick", leftCol, "TEKSMASTER", 22, FontStyle.Bold, new Color(1.0f, 0.90f, 0.36f), TextAnchor.MiddleCenter);
            _profileNicknameText.rectTransform.anchorMin = new Vector2(0f, 1f);
            _profileNicknameText.rectTransform.anchorMax = new Vector2(1f, 1f);
            _profileNicknameText.rectTransform.offsetMin = new Vector2(12f, -228f);
            _profileNicknameText.rectTransform.offsetMax = new Vector2(-12f, -194f);

            _profileCurrencyPair = CreateCurrencyPillPair(
                "ProfileCurrency",
                leftCol,
                new Vector2(246f, 26f),
                13,
                16f,
                showUnitLabels: false
            );
            _profileCurrencyPair.Root.anchorMin = new Vector2(0.5f, 1f);
            _profileCurrencyPair.Root.anchorMax = new Vector2(0.5f, 1f);
            _profileCurrencyPair.Root.anchoredPosition = new Vector2(0f, -241f);

            var prevCharBtn = CreateButton("ProfileCharPrevBtn", leftCol, "<", new Color(0.18f, 0.28f, 0.44f), 16, () =>
            {
                PlayerInventory.Instance?.CycleCharacterType(-1);
                PopulateProfileModal();
            });
            var prevRt = prevCharBtn.GetComponent<RectTransform>();
            prevRt.anchorMin = new Vector2(0.5f, 1f);
            prevRt.anchorMax = new Vector2(0.5f, 1f);
            prevRt.anchoredPosition = new Vector2(-105f, -280f);
            prevRt.sizeDelta = new Vector2(36f, 38f);

            var cycleCharBtn = CreateButton("ProfileCharCycleBtn", leftCol, "STREET KID (1/8)", new Color(0.88f, 0.24f, 0.24f), 13, () =>
            {
                PlayerInventory.Instance?.CycleCharacterType(1);
                PopulateProfileModal();
            });
            var ccRt = cycleCharBtn.GetComponent<RectTransform>();
            ccRt.anchorMin = new Vector2(0.5f, 1f);
            ccRt.anchorMax = new Vector2(0.5f, 1f);
            ccRt.anchoredPosition = new Vector2(0f, -280f);
            ccRt.sizeDelta = new Vector2(162f, 38f);
            _profileCharBtnImg = cycleCharBtn.GetComponent<Image>();
            _profileCharBtnText = cycleCharBtn.GetComponentInChildren<Text>();
            if (_profileCharBtnText != null)
            {
                _profileCharBtnText.resizeTextForBestFit = true;
                _profileCharBtnText.resizeTextMinSize = 10;
                _profileCharBtnText.resizeTextMaxSize = 13;
            }

            var nextCharBtn = CreateButton("ProfileCharNextBtn", leftCol, ">", new Color(0.18f, 0.28f, 0.44f), 16, () =>
            {
                PlayerInventory.Instance?.CycleCharacterType(1);
                PopulateProfileModal();
            });
            var nextRt = nextCharBtn.GetComponent<RectTransform>();
            nextRt.anchorMin = new Vector2(0.5f, 1f);
            nextRt.anchorMax = new Vector2(0.5f, 1f);
            nextRt.anchoredPosition = new Vector2(105f, -280f);
            nextRt.sizeDelta = new Vector2(36f, 38f);

            _profileCharSubText = CreateText("ProfileCharSub", leftCol, "Red Cap • Kalye Classic", 12, FontStyle.Italic, new Color(0.84f, 0.92f, 1.0f), TextAnchor.MiddleCenter);
            _profileCharSubText.rectTransform.anchorMin = new Vector2(0f, 1f);
            _profileCharSubText.rectTransform.anchorMax = new Vector2(1f, 1f);
            _profileCharSubText.rectTransform.offsetMin = new Vector2(12f, -328f);
            _profileCharSubText.rectTransform.offsetMax = new Vector2(-12f, -304f);

            // Rank Card inside Left Column
            var rankCard = CreateRoundedPanel("ProfileRankCard", leftCol, new Color(0.07f, 0.11f, 0.18f, 1f), Vector2.zero);
            rankCard.anchorMin = new Vector2(0f, 0f);
            rankCard.anchorMax = new Vector2(1f, 0f);
            rankCard.offsetMin = new Vector2(14f, 16f);
            rankCard.offsetMax = new Vector2(-14f, 182f);
            AddOutline(rankCard.gameObject, new Color(0.95f, 0.72f, 0.18f), 1.5f);

            var rankHdr = CreateText("RankHdr", rankCard, "BARANGAY RANK", 13, FontStyle.Bold, new Color(0.68f, 0.84f, 1.0f), TextAnchor.MiddleCenter);
            rankHdr.rectTransform.anchorMin = new Vector2(0f, 1f);
            rankHdr.rectTransform.anchorMax = new Vector2(1f, 1f);
            rankHdr.rectTransform.offsetMin = new Vector2(8f, -30f);
            rankHdr.rectTransform.offsetMax = new Vector2(-8f, -8f);

            _profileRankTitleText = CreateText("RankTitle", rankCard, "Baguhan (Rookie)", 18, FontStyle.Bold, new Color(1.0f, 0.88f, 0.28f), TextAnchor.MiddleCenter);
            _profileRankTitleText.rectTransform.anchorMin = new Vector2(0f, 1f);
            _profileRankTitleText.rectTransform.anchorMax = new Vector2(1f, 1f);
            _profileRankTitleText.rectTransform.offsetMin = new Vector2(8f, -66f);
            _profileRankTitleText.rectTransform.offsetMax = new Vector2(-8f, -32f);

            var rankBarBg = CreateRoundedPanel("RankBarBg", rankCard, new Color(0.04f, 0.06f, 0.12f, 1f), Vector2.zero);
            rankBarBg.anchorMin = new Vector2(0f, 0f);
            rankBarBg.anchorMax = new Vector2(1f, 0f);
            rankBarBg.offsetMin = new Vector2(14f, 52f);
            rankBarBg.offsetMax = new Vector2(-14f, 70f);

            var rankFillGo = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            rankFillGo.transform.SetParent(rankBarBg, false);
            var rfRt = rankFillGo.GetComponent<RectTransform>();
            rfRt.anchorMin = Vector2.zero;
            rfRt.anchorMax = new Vector2(0.1f, 1f);
            rfRt.offsetMin = new Vector2(2f, 2f);
            rfRt.offsetMax = new Vector2(-2f, -2f);
            _profileRankProgressFill = rankFillGo.GetComponent<Image>();
            _profileRankProgressFill.color = new Color(0.24f, 0.86f, 0.48f);

            _profileRankProgressText = CreateText("RankProgressTxt", rankCard, "0 / 1 Wins to Kalye Kid", 12, FontStyle.Bold, new Color(0.84f, 0.92f, 1.0f), TextAnchor.MiddleCenter);
            _profileRankProgressText.rectTransform.anchorMin = new Vector2(0f, 0f);
            _profileRankProgressText.rectTransform.anchorMax = new Vector2(1f, 0f);
            _profileRankProgressText.rectTransform.offsetMin = new Vector2(10f, 12f);
            _profileRankProgressText.rectTransform.offsetMax = new Vector2(-10f, 46f);

            // --- Right Column: Combat Record, Barangay Progress, Equipped Pamato, Earned Badges ---
            var rightCol = new GameObject("ProfileRightCol", typeof(RectTransform)).GetComponent<RectTransform>();
            rightCol.SetParent(window, false);
            rightCol.anchorMin = new Vector2(0f, 0f);
            rightCol.anchorMax = new Vector2(1f, 1f);
            rightCol.offsetMin = new Vector2(320f, 22f);
            rightCol.offsetMax = new Vector2(-24f, -68f);

            // 1. Combat Record Card
            var combatCard = CreateRoundedPanel("CombatRecordCard", rightCol, new Color(0.11f, 0.16f, 0.26f, 1f), Vector2.zero);
            combatCard.anchorMin = new Vector2(0f, 1f);
            combatCard.anchorMax = new Vector2(1f, 1f);
            combatCard.offsetMin = new Vector2(0f, -124f);
            combatCard.offsetMax = new Vector2(0f, 0f);
            AddOutline(combatCard.gameObject, new Color(0.32f, 0.68f, 0.94f), 1.5f);

            var combatHdr = CreateText("CombatHdr", combatCard, "COMBAT RECORD", 14, FontStyle.Bold, new Color(0.58f, 0.88f, 1.0f), TextAnchor.MiddleLeft);
            combatHdr.rectTransform.anchorMin = new Vector2(0f, 1f);
            combatHdr.rectTransform.anchorMax = new Vector2(1f, 1f);
            combatHdr.rectTransform.offsetMin = new Vector2(16f, -30f);
            combatHdr.rectTransform.offsetMax = new Vector2(-16f, -6f);

            _profileCombatStatsText = CreateText("CombatStats", combatCard, "", 14, FontStyle.Bold, Color.white, TextAnchor.MiddleLeft);
            _profileCombatStatsText.rectTransform.anchorMin = new Vector2(0f, 0f);
            _profileCombatStatsText.rectTransform.anchorMax = new Vector2(1f, 1f);
            _profileCombatStatsText.rectTransform.offsetMin = new Vector2(16f, 8f);
            _profileCombatStatsText.rectTransform.offsetMax = new Vector2(-16f, -32f);

            // 2. Barangay Progress Card
            var progCard = CreateRoundedPanel("BarangayProgressCard", rightCol, new Color(0.11f, 0.16f, 0.26f, 1f), Vector2.zero);
            progCard.anchorMin = new Vector2(0f, 1f);
            progCard.anchorMax = new Vector2(1f, 1f);
            progCard.offsetMin = new Vector2(0f, -242f);
            progCard.offsetMax = new Vector2(0f, -134f);
            AddOutline(progCard.gameObject, new Color(0.32f, 0.84f, 0.54f), 1.5f);

            var progHdr = CreateText("ProgHdr", progCard, "BARANGAY PROGRESS", 14, FontStyle.Bold, new Color(0.46f, 0.96f, 0.64f), TextAnchor.MiddleLeft);
            progHdr.rectTransform.anchorMin = new Vector2(0f, 1f);
            progHdr.rectTransform.anchorMax = new Vector2(1f, 1f);
            progHdr.rectTransform.offsetMin = new Vector2(16f, -30f);
            progHdr.rectTransform.offsetMax = new Vector2(-16f, -6f);

            _profileProgressStatsText = CreateText("ProgStats", progCard, "", 14, FontStyle.Bold, Color.white, TextAnchor.MiddleLeft);
            _profileProgressStatsText.rectTransform.anchorMin = new Vector2(0f, 0f);
            _profileProgressStatsText.rectTransform.anchorMax = new Vector2(1f, 1f);
            _profileProgressStatsText.rectTransform.offsetMin = new Vector2(16f, 8f);
            _profileProgressStatsText.rectTransform.offsetMax = new Vector2(-16f, -32f);

            // 3. Equipped Pamato Card
            var pamatoCard = CreateRoundedPanel("EquippedPamatoCard", rightCol, new Color(0.11f, 0.16f, 0.26f, 1f), Vector2.zero);
            pamatoCard.anchorMin = new Vector2(0f, 1f);
            pamatoCard.anchorMax = new Vector2(1f, 1f);
            pamatoCard.offsetMin = new Vector2(0f, -406f);
            pamatoCard.offsetMax = new Vector2(0f, -252f);
            AddOutline(pamatoCard.gameObject, new Color(0.95f, 0.76f, 0.22f), 1.5f);

            var pamHdr = CreateText("PamatoHdr", pamatoCard, "EQUIPPED PAMATO CARD", 14, FontStyle.Bold, new Color(1.0f, 0.88f, 0.34f), TextAnchor.MiddleLeft);
            pamHdr.rectTransform.anchorMin = new Vector2(0f, 1f);
            pamHdr.rectTransform.anchorMax = new Vector2(1f, 1f);
            pamHdr.rectTransform.offsetMin = new Vector2(16f, -28f);
            pamHdr.rectTransform.offsetMax = new Vector2(-16f, -6f);

            var cardFrame = CreateRoundedPanel("ProfilePamatoFrame", pamatoCard, Color.white, new Vector2(84f, 114f));
            cardFrame.anchorMin = new Vector2(0f, 0.5f);
            cardFrame.anchorMax = new Vector2(0f, 0.5f);
            cardFrame.anchoredPosition = new Vector2(58f, -10f);
            _profilePamatoFrame = cardFrame.GetComponent<Image>();

            var cardInner = CreateRoundedPanel("Inner", cardFrame, new Color(0.08f, 0.10f, 0.16f), Vector2.zero);
            StretchFull(cardInner, 4f);
            _profilePamatoPortrait = CreateImage("Portrait", cardInner, null);
            StretchFull(_profilePamatoPortrait.rectTransform, 2f);

            _profilePamatoTitleText = CreateText("PamatoTitle", pamatoCard, "", 16, FontStyle.Bold, Color.white, TextAnchor.MiddleLeft);
            _profilePamatoTitleText.rectTransform.anchorMin = new Vector2(0f, 0.5f);
            _profilePamatoTitleText.rectTransform.anchorMax = new Vector2(1f, 1f);
            _profilePamatoTitleText.rectTransform.offsetMin = new Vector2(114f, 0f);
            _profilePamatoTitleText.rectTransform.offsetMax = new Vector2(-16f, -30f);

            _profilePamatoStatsText = CreateText("PamatoStats", pamatoCard, "", 13, FontStyle.Normal, new Color(0.84f, 0.92f, 1.0f), TextAnchor.MiddleLeft);
            _profilePamatoStatsText.rectTransform.anchorMin = new Vector2(0f, 0f);
            _profilePamatoStatsText.rectTransform.anchorMax = new Vector2(1f, 0.56f);
            _profilePamatoStatsText.rectTransform.offsetMin = new Vector2(114f, 8f);
            _profilePamatoStatsText.rectTransform.offsetMax = new Vector2(-16f, -4f);

            // 4. Earned Badges Row
            var badgesCard = CreateRoundedPanel("EarnedBadgesCard", rightCol, new Color(0.11f, 0.16f, 0.26f, 1f), Vector2.zero);
            badgesCard.anchorMin = new Vector2(0f, 0f);
            badgesCard.anchorMax = new Vector2(1f, 0f);
            badgesCard.offsetMin = new Vector2(0f, 0f);
            badgesCard.offsetMax = new Vector2(0f, 118f);
            AddOutline(badgesCard.gameObject, new Color(0.76f, 0.44f, 0.96f), 1.5f);

            var badgeHdr = CreateText("BadgesHdr", badgesCard, "EARNED BARANGAY BADGES", 14, FontStyle.Bold, new Color(0.88f, 0.72f, 1.0f), TextAnchor.MiddleLeft);
            badgeHdr.rectTransform.anchorMin = new Vector2(0f, 1f);
            badgeHdr.rectTransform.anchorMax = new Vector2(1f, 1f);
            badgeHdr.rectTransform.offsetMin = new Vector2(16f, -28f);
            badgeHdr.rectTransform.offsetMax = new Vector2(-16f, -6f);

            var badgesRowGo = new GameObject("BadgesRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            badgesRowGo.transform.SetParent(badgesCard, false);
            var brRt = badgesRowGo.GetComponent<RectTransform>();
            brRt.anchorMin = Vector2.zero;
            brRt.anchorMax = Vector2.one;
            brRt.offsetMin = new Vector2(12f, 12f);
            brRt.offsetMax = new Vector2(-12f, -32f);
            var hlg = badgesRowGo.GetComponent<HorizontalLayoutGroup>();
            hlg.spacing = 8f;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = true;
            hlg.childForceExpandHeight = true;
            _profileBadgesRow = badgesRowGo.transform;

            _profileModal.SetActive(false);
        }

        public void ToggleProfileModal()
        {
            if (TeksMatchManager.Instance != null && TeksMatchManager.Instance.State != MatchState.Idle) return;
            bool next = _profileModal != null && !_profileModal.activeSelf;
            CloseAllModals();
            if (next)
            {
                PopulateProfileModal();
                _profileModal.SetActive(true);
                SyncPlayerMovementLock();
            }
        }

        private void PopulateProfileModal()
        {
            var inv = PlayerInventory.Instance;
            if (inv == null) return;

            var charType = inv.SelectedCharacterType;
            var charPreset = TeksCharacterPresets.GetPreset(charType);
            int charIdx = Mathf.Clamp((int)charType, 0, TeksCharacterPresets.Count - 1);

            if (_profileAvatarImg != null)
            {
                _profileAvatarImg.sprite = CharacterResourceGenerator.GetCharacterPortraitSprite(charType);
            }
            if (_profileNicknameText != null)
            {
                _profileNicknameText.text = inv.PlayerNickname.ToUpper();
            }
            UpdateCurrencyPillPair(_profileCurrencyPair, inv.Coins, inv.Gems, false);
            if (_profileCharBtnText != null)
            {
                _profileCharBtnText.text = $"{charPreset.DisplayName.ToUpper()} ({charIdx + 1}/{TeksCharacterPresets.Count})";
            }
            if (_profileCharBtnImg != null)
            {
                _profileCharBtnImg.color = charPreset.AccentColor;
            }
            if (_profileCharSubText != null)
            {
                _profileCharSubText.text = charPreset.Subtitle;
            }

            if (_profileRankTitleText != null)
            {
                _profileRankTitleText.text = inv.GetBarangayRankTitle().ToUpper();
            }

            GetNextRankProgress(inv.MatchesWon, out string nextRankName, out int tierFloor, out int tierTarget, out bool isMaxRank);
            if (_profileRankProgressFill != null)
            {
                float ratio = isMaxRank
                    ? 1f
                    : Mathf.Clamp01((float)(inv.MatchesWon - tierFloor) / Mathf.Max(1, tierTarget - tierFloor));
                _profileRankProgressFill.rectTransform.anchorMax = new Vector2(Mathf.Max(0.05f, ratio), 1f);
                _profileRankProgressFill.color = isMaxRank ? new Color(1.0f, 0.84f, 0.22f) : new Color(0.24f, 0.86f, 0.48f);
            }
            if (_profileRankProgressText != null)
            {
                _profileRankProgressText.text = isMaxRank
                    ? $"MAX BARANGAY RANK ACHIEVED! ({inv.MatchesWon} Wins)"
                    : $"{inv.MatchesWon} / {tierTarget} Wins to {nextRankName}";
            }

            int wins = inv.MatchesWon;
            int losses = Mathf.Max(0, inv.MatchesPlayed - inv.MatchesWon);
            int winRate = inv.MatchesPlayed > 0 ? Mathf.RoundToInt((float)wins / inv.MatchesPlayed * 100f) : 0;
            if (_profileCombatStatsText != null)
            {
                _profileCombatStatsText.text =
                    $"Wins: {wins}    •    Losses: {losses}    •    Win Rate: {winRate}%\n" +
                    $"Current Streak: {inv.WinStreak}    •    Best Streak: {inv.BestWinStreak}\n" +
                    $"Tournaments Won: {inv.TournamentsWon}    •    Total Matches: {inv.MatchesPlayed}";
            }

            int uniqueCards = inv.OwnedCards != null ? inv.OwnedCards.Count : 0;
            int totalCards = TeksDatabase.AllCards != null ? TeksDatabase.AllCards.Count : 41;
            int areasUnlocked = GetUnlockedAreaCount(inv);
            int totalRivals = (BarangayCourtBuilder.Instance != null && BarangayCourtBuilder.Instance.SpawnedOpponents != null && BarangayCourtBuilder.Instance.SpawnedOpponents.Count > 0)
                ? BarangayCourtBuilder.Instance.SpawnedOpponents.Count
                : 28;
            int rivalsDefeated = inv.DefeatedNpcIds != null ? inv.DefeatedNpcIds.Count : 0;

            if (_profileProgressStatsText != null)
            {
                _profileProgressStatsText.text =
                    $"Unique Cards Collected: {uniqueCards} / {totalCards}    •    Barangay Areas Unlocked: {areasUnlocked} / 5\n" +
                    $"Rivals Defeated: {rivalsDefeated} / {totalRivals}    •    Total Matches Played: {inv.MatchesPlayed}";
            }

            var equipped = inv.GetEquippedPamato(out var pamatoDef);
            if (equipped != null && pamatoDef != null)
            {
                Color rCol = TeksDatabase.GetRarityColor(pamatoDef.Rarity);
                if (_profilePamatoFrame != null) _profilePamatoFrame.color = rCol;
                if (_profilePamatoPortrait != null) _profilePamatoPortrait.sprite = CardArtGenerator.GetCardPortraitSprite(pamatoDef, equipped.StarRank);
                if (_profilePamatoTitleText != null)
                {
                    string fusionLabel = equipped.FusionStage > 0 ? $"  •  Fusion +{equipped.FusionStage}" : "  •  Base Form";
                    _profilePamatoTitleText.text = $"{pamatoDef.Name.ToUpper()}  ({TeksDatabase.GetRarityName(pamatoDef.Rarity)})  •  Lv.{equipped.Level}/5{fusionLabel}";
                    _profilePamatoTitleText.color = rCol;
                }
                if (_profilePamatoStatsText != null)
                {
                    int chubPct = Mathf.RoundToInt(TeksMatchManager.CalculatePlayerChubProbability(pamatoDef.Rarity, equipped.StarRank) * 100f);
                    _profilePamatoStatsText.text =
                        $"HP: {equipped.GetHP(pamatoDef)}   |   ATK: {equipped.GetAtk(pamatoDef)}   |   AGI: {equipped.GetAgility(pamatoDef)}   |   DEF: {equipped.GetDef(pamatoDef)}   |   PWR: {equipped.GetPower(pamatoDef)}\n" +
                        $"Category: {TeksDatabase.GetCategoryName(pamatoDef.Category)}   •   Match Win Rate: {chubPct}% CHUB";
                }
            }

            if (_profileBadgesRow != null)
            {
                for (int i = _profileBadgesRow.childCount - 1; i >= 0; i--)
                {
                    var child = _profileBadgesRow.GetChild(i);
                    child.gameObject.SetActive(false);
                    child.SetParent(null, false);
                    Destroy(child.gameObject);
                }

                AddProfileBadgePill(_profileBadgesRow, "Hot Hand", "3+ Streak", inv.BestWinStreak >= 3, new Color(0.92f, 0.44f, 0.16f));
                AddProfileBadgePill(_profileBadgesRow, "Teks Veteran", "10+ Matches", inv.MatchesPlayed >= 10, new Color(0.20f, 0.72f, 0.56f));
                AddProfileBadgePill(_profileBadgesRow, "Collector", "10+ Cards", uniqueCards >= 10, new Color(0.24f, 0.54f, 0.90f));
                AddProfileBadgePill(_profileBadgesRow, "Tourney Champ", "1+ Trophy", inv.TournamentsWon >= 1, new Color(0.88f, 0.66f, 0.14f));
                AddProfileBadgePill(_profileBadgesRow, "Barangay Legend", "10+ Wins", wins >= 10, new Color(0.68f, 0.30f, 0.88f));
            }
        }

        private static void GetNextRankProgress(int matchesWon, out string nextRankName, out int tierFloor, out int tierTarget, out bool isMaxRank)
        {
            if (matchesWon >= 15)
            {
                nextRankName = "GRAND TEKS MASTER";
                tierFloor = 15;
                tierTarget = 15;
                isMaxRank = true;
            }
            else if (matchesWon >= 10)
            {
                nextRankName = "GRAND TEKS MASTER";
                tierFloor = 10;
                tierTarget = 15;
                isMaxRank = false;
            }
            else if (matchesWon >= 6)
            {
                nextRankName = "Barangay Legend";
                tierFloor = 6;
                tierTarget = 10;
                isMaxRank = false;
            }
            else if (matchesWon >= 3)
            {
                nextRankName = "Court Champion";
                tierFloor = 3;
                tierTarget = 6;
                isMaxRank = false;
            }
            else if (matchesWon >= 1)
            {
                nextRankName = "Kanto Striker";
                tierFloor = 1;
                tierTarget = 3;
                isMaxRank = false;
            }
            else
            {
                nextRankName = "Kalye Kid";
                tierFloor = 0;
                tierTarget = 1;
                isMaxRank = false;
            }
        }

        private void AddProfileBadgePill(Transform parent, string title, string criteria, bool earned, Color earnedColor)
        {
            Color bg = earned ? earnedColor : new Color(0.14f, 0.17f, 0.24f, 0.90f);
            var pill = CreateRoundedPanel("Badge_" + title, parent, bg, new Vector2(104f, 66f));
            AddOutline(pill.gameObject, earned ? new Color(1.0f, 0.92f, 0.48f) : new Color(0.28f, 0.34f, 0.44f), earned ? 2f : 1f);

            string label = earned ? $"★ {title}\nUNLOCKED" : $"{title}\n({criteria})";
            var txt = CreateText("BadgeTxt", pill, label, 11, FontStyle.Bold, earned ? Color.white : new Color(0.56f, 0.62f, 0.72f), TextAnchor.MiddleCenter);
            StretchFull(txt.rectTransform, 4f);
        }

        private static int GetUnlockedAreaCount(PlayerInventory inv)
        {
            if (inv == null) return 5;
            int count = 0;
            for (int i = 0; i < 5; i++)
            {
                if (inv.IsAreaUnlocked((BarangayAreaId)i)) count++;
            }
            return count;
        }

        // =====================================================================
        // 6. PAUSE MENU ([Esc]) & SETTINGS MODAL (Master/BGM/SFX/Mute/Fullscreen)
        // =====================================================================

        private void CreatePauseModal()
        {
            _pauseModal = CreateModalBackdrop("PauseMenuModal", new Vector2(520f, 550f), out RectTransform window);
            window.GetComponent<Image>().color = new Color(0.09f, 0.11f, 0.16f, 0.99f);
            AddOutline(window.gameObject, new Color(0.86f, 0.68f, 0.24f), 1.8f);

            // Header Bar
            var headerBar = CreateRoundedPanel("PauseHeaderBar", window, new Color(0.05f, 0.08f, 0.15f, 1f), Vector2.zero);
            headerBar.anchorMin = new Vector2(0f, 1f);
            headerBar.anchorMax = new Vector2(1f, 1f);
            headerBar.offsetMin = new Vector2(2f, -64f);
            headerBar.offsetMax = new Vector2(-2f, -2f);
            headerBar.GetComponent<Image>().raycastTarget = false;

            var headerGoldRule = CreateRoundedPanel("PauseHeaderGoldRule", headerBar, new Color(0.96f, 0.76f, 0.24f), Vector2.zero);
            headerGoldRule.anchorMin = new Vector2(0f, 0f);
            headerGoldRule.anchorMax = new Vector2(1f, 0f);
            headerGoldRule.offsetMin = Vector2.zero;
            headerGoldRule.offsetMax = new Vector2(0f, 2f);
            headerGoldRule.GetComponent<Image>().raycastTarget = false;

            var title = CreateText("PauseTitle", headerBar, "GAME PAUSED", 28, FontStyle.Bold, new Color(1.0f, 0.85f, 0.26f), TextAnchor.MiddleCenter);
            StretchFull(title.rectTransform, 6f);
            AddTextShadow(title.gameObject);

            var closeBtn = CreateButton("PauseCloseBtn", headerBar, "X", new Color(0.84f, 0.20f, 0.20f), 17, CloseAllModals);
            var closeRt = closeBtn.GetComponent<RectTransform>();
            closeRt.anchorMin = new Vector2(1f, 0.5f);
            closeRt.anchorMax = new Vector2(1f, 0.5f);
            closeRt.anchoredPosition = new Vector2(-28f, 0f);
            closeRt.sizeDelta = new Vector2(36f, 36f);

            // Player Snapshot Card (464 x 76)
            var snapshotCard = CreateRoundedPanel("PauseSnapshotCard", window, new Color(0.10f, 0.15f, 0.25f, 0.96f), new Vector2(464f, 76f));
            snapshotCard.anchorMin = new Vector2(0.5f, 1f);
            snapshotCard.anchorMax = new Vector2(0.5f, 1f);
            snapshotCard.pivot = new Vector2(0.5f, 1f);
            snapshotCard.anchoredPosition = new Vector2(0f, -78f);
            snapshotCard.GetComponent<Image>().raycastTarget = false;
            AddOutline(snapshotCard.gameObject, new Color(0.28f, 0.42f, 0.64f), 1.4f);

            var avatarFrame = CreateRoundedPanel("PauseAvatarFrame", snapshotCard, new Color(0.06f, 0.09f, 0.16f), new Vector2(54f, 54f));
            avatarFrame.anchorMin = new Vector2(0f, 0.5f);
            avatarFrame.anchorMax = new Vector2(0f, 0.5f);
            avatarFrame.pivot = new Vector2(0f, 0.5f);
            avatarFrame.anchoredPosition = new Vector2(12f, 0f);
            avatarFrame.GetComponent<Image>().raycastTarget = false;
            AddOutline(avatarFrame.gameObject, new Color(0.96f, 0.78f, 0.28f), 1.5f);

            _pauseAvatarImg = CreateImage("PauseAvatarImg", avatarFrame, CharacterResourceGenerator.GetCharacterPortraitSprite(PlayerCharacterType.StreetKid));
            _pauseAvatarImg.preserveAspect = true;
            StretchFull(_pauseAvatarImg.rectTransform, 3f);

            _pauseProfileNameText = CreateText("PauseProfileName", snapshotCard, "PLAYER  •  KALYE ROOKIE", 16, FontStyle.Bold, new Color(1.0f, 0.92f, 0.58f), TextAnchor.MiddleLeft);
            _pauseProfileNameText.resizeTextForBestFit = true;
            _pauseProfileNameText.resizeTextMinSize = 12;
            _pauseProfileNameText.resizeTextMaxSize = 16;
            _pauseProfileNameText.rectTransform.anchorMin = new Vector2(0f, 0.5f);
            _pauseProfileNameText.rectTransform.anchorMax = new Vector2(1f, 1f);
            _pauseProfileNameText.rectTransform.offsetMin = new Vector2(78f, 0f);
            _pauseProfileNameText.rectTransform.offsetMax = new Vector2(-14f, -8f);
            AddTextShadow(_pauseProfileNameText.gameObject);

            _pauseStatusText = CreateText("PauseStatus", snapshotCard, "0 Coins  •  0 Gems  •  0/41 Cards", 13, FontStyle.Bold, new Color(0.76f, 0.90f, 1.0f), TextAnchor.MiddleLeft);
            _pauseStatusText.resizeTextForBestFit = true;
            _pauseStatusText.resizeTextMinSize = 10;
            _pauseStatusText.resizeTextMaxSize = 13;
            _pauseStatusText.rectTransform.anchorMin = new Vector2(0f, 0f);
            _pauseStatusText.rectTransform.anchorMax = new Vector2(1f, 0.5f);
            _pauseStatusText.rectTransform.offsetMin = new Vector2(78f, 8f);
            _pauseStatusText.rectTransform.offsetMax = new Vector2(-14f, 0f);

            // 1. Hero Resume Button
            var resumeBtn = CreateStyledMenuButton(
                "PauseResumeBtn",
                window,
                "RESUME GAME  [ESC]",
                new Color(0.16f, 0.72f, 0.34f),
                new Color(0.60f, 1.0f, 0.70f),
                new Vector2(0f, -196f),
                new Vector2(464f, 52f),
                19,
                null,
                CloseAllModals,
                outlineDist: 2.0f
            );
            var rRt = resumeBtn.GetComponent<RectTransform>();
            rRt.anchorMin = new Vector2(0.5f, 1f);
            rRt.anchorMax = new Vector2(0.5f, 1f);
            rRt.pivot = new Vector2(0.5f, 0.5f);
            rRt.anchoredPosition = new Vector2(0f, -196f);

            // 2. Side-by-side Settings & Save Game Row
            var settingsBtn = CreateStyledMenuButton(
                "PauseSettingsBtn",
                window,
                "SETTINGS",
                new Color(0.18f, 0.46f, 0.80f),
                new Color(0.46f, 0.76f, 1.0f),
                new Vector2(-119f, -260f),
                new Vector2(226f, 48f),
                15,
                "settings",
                () =>
                {
                    _openedSettingsFromPause = true;
                    _pauseModal.SetActive(false);
                    RefreshSettingsModal();
                    _settingsModal.SetActive(true);
                    SyncPlayerMovementLock();
                }
            );
            var sRt = settingsBtn.GetComponent<RectTransform>();
            sRt.anchorMin = new Vector2(0.5f, 1f);
            sRt.anchorMax = new Vector2(0.5f, 1f);
            sRt.pivot = new Vector2(0.5f, 0.5f);
            sRt.anchoredPosition = new Vector2(-119f, -260f);

            var saveBtn = CreateStyledMenuButton(
                "PauseSaveBtn",
                window,
                "SAVE GAME",
                new Color(0.80f, 0.50f, 0.12f),
                new Color(1.0f, 0.82f, 0.36f),
                new Vector2(119f, -260f),
                new Vector2(226f, 48f),
                15,
                "star",
                () =>
                {
                    var inv = PlayerInventory.Instance;
                    bool ok = inv != null && inv.SaveToDisk();
                    TeksAudioManager.Instance?.PlayCoinClink();
                    if (ok)
                    {
                        string nick = inv.PlayerNickname;
                        int coins = inv.Coins;
                        int cardCount = inv.OwnedCards != null ? inv.OwnedCards.Count : 0;
                        if (_pauseStatusText != null)
                        {
                            _pauseStatusText.text = $"✓ Game Saved! ({nick} • {coins:N0}c • {cardCount} Cards • {DateTime.Now:HH:mm})";
                        }
                        ShowToast("✓ Progress Saved Successfully! Your cards, coins & stats are safe.");
                    }
                    else
                    {
                        const string fallbackMsg = "Could not write save file — local profile synced.";
                        if (_pauseStatusText != null) _pauseStatusText.text = fallbackMsg;
                        ShowToast(fallbackMsg);
                    }
                }
            );
            var svRt = saveBtn.GetComponent<RectTransform>();
            svRt.anchorMin = new Vector2(0.5f, 1f);
            svRt.anchorMax = new Vector2(0.5f, 1f);
            svRt.pivot = new Vector2(0.5f, 0.5f);
            svRt.anchoredPosition = new Vector2(119f, -260f);

            // 2b. Full-Width How To Play Button
            var howToPlayBtn = CreateStyledMenuButton(
                "PauseHowToPlayBtn",
                window,
                "HOW TO PLAY",
                new Color(0.16f, 0.22f, 0.34f),
                new Color(0.95f, 0.76f, 0.24f),
                new Vector2(0f, -318f),
                new Vector2(464f, 46f),
                15,
                null,
                () =>
                {
                    _openedHowToPlayFromPause = true;
                    _pauseModal.SetActive(false);
                    if (_howToPlayModal != null) _howToPlayModal.SetActive(true);
                    SyncPlayerMovementLock();
                },
                accentBarColor: new Color(0.95f, 0.76f, 0.24f)
            );
            var htpRt = howToPlayBtn.GetComponent<RectTransform>();
            htpRt.anchorMin = new Vector2(0.5f, 1f);
            htpRt.anchorMax = new Vector2(0.5f, 1f);
            htpRt.pivot = new Vector2(0.5f, 0.5f);
            htpRt.anchoredPosition = new Vector2(0f, -318f);

            // 3. Divider Line
            var divider = CreateRoundedPanel("PauseDivider", window, new Color(0.24f, 0.34f, 0.50f, 0.72f), new Vector2(464f, 2f));
            divider.anchorMin = new Vector2(0.5f, 1f);
            divider.anchorMax = new Vector2(0.5f, 1f);
            divider.pivot = new Vector2(0.5f, 0.5f);
            divider.anchoredPosition = new Vector2(0f, -358f);
            divider.GetComponent<Image>().raycastTarget = false;

            // 4. Return to Main Menu
            var mainMenuBtn = CreateStyledMenuButton(
                "PauseMainMenuBtn",
                window,
                "RETURN TO MAIN MENU",
                new Color(0.28f, 0.36f, 0.52f),
                new Color(0.54f, 0.66f, 0.86f),
                new Vector2(0f, -396f),
                new Vector2(464f, 46f),
                16,
                null,
                () =>
                {
                    PlayerInventory.Instance?.SaveToDisk();
                    TeksGameModeManager.Instance?.ExitActiveMode(true);
                    ShowMainMenu();
                }
            );
            var mRt = mainMenuBtn.GetComponent<RectTransform>();
            mRt.anchorMin = new Vector2(0.5f, 1f);
            mRt.anchorMax = new Vector2(0.5f, 1f);
            mRt.pivot = new Vector2(0.5f, 0.5f);
            mRt.anchoredPosition = new Vector2(0f, -396f);

            // 5. Exit Game
            var exitBtn = CreateStyledMenuButton(
                "PauseExitBtn",
                window,
                "EXIT GAME",
                new Color(0.74f, 0.19f, 0.22f),
                new Color(1.0f, 0.48f, 0.50f),
                new Vector2(0f, -454f),
                new Vector2(464f, 46f),
                16,
                null,
                OnExitGameClicked
            );
            var eRt = exitBtn.GetComponent<RectTransform>();
            eRt.anchorMin = new Vector2(0.5f, 1f);
            eRt.anchorMax = new Vector2(0.5f, 1f);
            eRt.pivot = new Vector2(0.5f, 0.5f);
            eRt.anchoredPosition = new Vector2(0f, -454f);

            // Footer Hint
            var footerHint = CreateText("PauseFooterHint", window, "Press [ESC] anytime to resume  •  Auto-save enabled", 12, FontStyle.Italic, new Color(0.58f, 0.70f, 0.86f), TextAnchor.MiddleCenter);
            footerHint.rectTransform.anchorMin = new Vector2(0.5f, 1f);
            footerHint.rectTransform.anchorMax = new Vector2(0.5f, 1f);
            footerHint.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            footerHint.rectTransform.anchoredPosition = new Vector2(0f, -514f);
            footerHint.rectTransform.sizeDelta = new Vector2(464f, 24f);

            _pauseModal.SetActive(false);
        }

        public void TogglePauseModal()
        {
            if (_startScreenRoot != null && _startScreenRoot.activeSelf) return;
            if (TeksMatchManager.Instance != null && TeksMatchManager.Instance.State != MatchState.Idle) return;

            bool next = _pauseModal != null && !_pauseModal.activeSelf;
            CloseAllModals();
            if (next)
            {
                if (PlayerInventory.Instance != null)
                {
                    var inv = PlayerInventory.Instance;
                    if (_pauseAvatarImg != null)
                    {
                        _pauseAvatarImg.sprite = CharacterResourceGenerator.GetCharacterPortraitSprite(inv.SelectedCharacterType);
                    }
                    if (_pauseProfileNameText != null)
                    {
                        _pauseProfileNameText.text = $"{inv.PlayerNickname.ToUpper()}  •  {inv.GetBarangayRankTitle()}";
                    }
                    if (_pauseStatusText != null)
                    {
                        int ownedCount = inv.OwnedCards != null ? inv.OwnedCards.Count : 0;
                        int totalCards = TeksDatabase.AllCards != null ? TeksDatabase.AllCards.Count : 41;
                        _pauseStatusText.text = $"{inv.Coins:N0} Coins  •  {inv.Gems:N0} Gems  •  {ownedCount}/{totalCards} Cards";
                    }
                }
                _pauseModal.SetActive(true);
                SyncPlayerMovementLock();
            }
        }

        private void CreateExitConfirmModal()
        {
            _exitConfirmModal = CreateModalBackdrop("ExitConfirmModal", new Vector2(520f, 266f), out RectTransform window);
            AddOutline(window.gameObject, new Color(0.96f, 0.56f, 0.18f), 2.5f);

            var title = CreateText("ExitConfirmTitle", window, "EXIT GAME?", 28, FontStyle.Bold, new Color(1.0f, 0.68f, 0.22f), TextAnchor.MiddleCenter);
            title.rectTransform.anchorMin = new Vector2(0f, 1f);
            title.rectTransform.anchorMax = new Vector2(1f, 1f);
            title.rectTransform.offsetMin = new Vector2(20f, -64f);
            title.rectTransform.offsetMax = new Vector2(-20f, -16f);

            var body = CreateText(
                "ExitConfirmBody",
                window,
                "Are you sure you want to exit 3D Teks Master?\nYour progress will be saved automatically before quitting.",
                16,
                FontStyle.Normal,
                new Color(0.88f, 0.94f, 1.0f),
                TextAnchor.MiddleCenter
            );
            body.rectTransform.anchorMin = new Vector2(0f, 0.34f);
            body.rectTransform.anchorMax = new Vector2(1f, 0.74f);
            body.rectTransform.offsetMin = new Vector2(24f, 0f);
            body.rectTransform.offsetMax = new Vector2(-24f, 0f);

            var confirmBtn = CreateButton("ConfirmExitYesBtn", window, "YES, EXIT", new Color(0.80f, 0.20f, 0.22f), 17, ConfirmExitGame);
            var yRt = confirmBtn.GetComponent<RectTransform>();
            yRt.anchoredPosition = new Vector2(-114f, -84f);
            yRt.sizeDelta = new Vector2(204f, 48f);

            var cancelBtn = CreateButton("ConfirmExitCancelBtn", window, "CANCEL", new Color(0.20f, 0.62f, 0.36f), 17, () =>
            {
                if (_exitConfirmModal != null) _exitConfirmModal.SetActive(false);
                SyncPlayerMovementLock();
            });
            var cRt = cancelBtn.GetComponent<RectTransform>();
            cRt.anchoredPosition = new Vector2(114f, -84f);
            cRt.sizeDelta = new Vector2(204f, 48f);

            _exitConfirmModal.SetActive(false);
        }

        private void CreateSettingsModal()
        {
            _settingsModal = CreateModalBackdrop("SettingsModal", new Vector2(680f, 540f), out RectTransform window);

            var header = CreateText("SettingsHeader", window, "AUDIO & DISPLAY SETTINGS", 26, FontStyle.Bold, new Color(1.0f, 0.85f, 0.28f), TextAnchor.MiddleLeft);
            header.rectTransform.anchorMin = new Vector2(0f, 1f);
            header.rectTransform.anchorMax = new Vector2(0.85f, 1f);
            header.rectTransform.offsetMin = new Vector2(28f, -56f);
            header.rectTransform.offsetMax = new Vector2(0f, -12f);

            var closeBtn = CreateButton("CloseSettingsBtn", window, "X", new Color(0.84f, 0.20f, 0.20f), 18, CloseSettingsModal);
            var closeRt = closeBtn.GetComponent<RectTransform>();
            closeRt.anchorMin = new Vector2(1f, 1f);
            closeRt.anchorMax = new Vector2(1f, 1f);
            closeRt.anchoredPosition = new Vector2(-34f, -34f);
            closeRt.sizeDelta = new Vector2(40f, 40f);

            BuildVolumeControlRow(
                window,
                "MASTER VOLUME",
                122f,
                out _settingsMasterValText,
                out _settingsMasterSlider,
                val => SetAudioVolume(0, val),
                delta => AdjustAudioVolume(0, delta)
            );

            BuildVolumeControlRow(
                window,
                "BGM MUSIC VOLUME",
                46f,
                out _settingsBgmValText,
                out _settingsBgmSlider,
                val => SetAudioVolume(1, val),
                delta => AdjustAudioVolume(1, delta)
            );

            BuildVolumeControlRow(
                window,
                "SFX SOUND VOLUME",
                -30f,
                out _settingsSfxValText,
                out _settingsSfxSlider,
                val => SetAudioVolume(2, val),
                delta => AdjustAudioVolume(2, delta)
            );

            var muteBtn = CreateButton("MuteToggleBtn", window, "AUDIO: ON (UNMUTED)", new Color(0.18f, 0.64f, 0.36f), 16, () =>
            {
                var settings = GetWorkingAudioSettings();
                settings.IsMuted = !settings.IsMuted;
                ApplyAndSaveAudioSettings(settings);
            });
            var mRt = muteBtn.GetComponent<RectTransform>();
            mRt.anchoredPosition = new Vector2(-150f, -112f);
            mRt.sizeDelta = new Vector2(276f, 46f);
            _settingsMuteBtnImg = muteBtn.GetComponent<Image>();
            _settingsMuteBtnText = muteBtn.GetComponentInChildren<Text>();

            var fsBtn = CreateButton("FullscreenToggleBtn", window, "DISPLAY: FULLSCREEN", new Color(0.20f, 0.50f, 0.84f), 16, () =>
            {
                var settings = GetWorkingAudioSettings();
                settings.IsFullscreen = !settings.IsFullscreen;
                Screen.fullScreenMode = settings.IsFullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
                Screen.fullScreen = settings.IsFullscreen;
                ApplyAndSaveAudioSettings(settings);
            });
            var fRt = fsBtn.GetComponent<RectTransform>();
            fRt.anchoredPosition = new Vector2(150f, -112f);
            fRt.sizeDelta = new Vector2(276f, 46f);
            _settingsFullscreenBtnImg = fsBtn.GetComponent<Image>();
            _settingsFullscreenBtnText = fsBtn.GetComponentInChildren<Text>();

            var gameMenuBtn = CreateButton("SettingsGameMenuBtn", window, "GAME MENU [ESC]", new Color(0.28f, 0.36f, 0.50f), 16, () =>
            {
                _openedSettingsFromPause = false;
                if (_settingsModal != null) _settingsModal.SetActive(false);
                TogglePauseModal();
            });
            var gmRt = gameMenuBtn.GetComponent<RectTransform>();
            gmRt.anchoredPosition = new Vector2(-128f, -196f);
            gmRt.sizeDelta = new Vector2(228f, 48f);
            _settingsGameMenuBtn = gameMenuBtn.gameObject;

            var doneBtn = CreateButton("DoneSettingsBtn", window, "SAVE & DONE", new Color(0.18f, 0.74f, 0.34f), 17, CloseSettingsModal);
            _settingsDoneBtnRt = doneBtn.GetComponent<RectTransform>();
            _settingsDoneBtnRt.anchoredPosition = new Vector2(128f, -196f);
            _settingsDoneBtnRt.sizeDelta = new Vector2(228f, 48f);

            _settingsModal.SetActive(false);
        }

        public void ToggleSettingsModal()
        {
            if (TeksMatchManager.Instance != null && TeksMatchManager.Instance.State != MatchState.Idle) return;
            bool next = _settingsModal != null && !_settingsModal.activeSelf;
            CloseAllModals();
            if (next)
            {
                _openedSettingsFromPause = false;
                RefreshSettingsModal();
                _settingsModal.SetActive(true);
                SyncPlayerMovementLock();
            }
        }

        private void BuildVolumeControlRow(
            RectTransform parent,
            string label,
            float yOffset,
            out Text valueText,
            out Slider slider,
            Action<float> onValueChanged,
            Action<float> onDelta)
        {
            var row = CreateRoundedPanel("VolRow_" + label, parent, new Color(0.12f, 0.17f, 0.27f, 1f), new Vector2(616f, 62f));
            row.anchoredPosition = new Vector2(0f, yOffset);

            var lbl = CreateText("Label", row, label, 15, FontStyle.Bold, Color.white, TextAnchor.MiddleLeft);
            lbl.rectTransform.anchorMin = new Vector2(0f, 0f);
            lbl.rectTransform.anchorMax = new Vector2(0.32f, 1f);
            lbl.rectTransform.offsetMin = new Vector2(16f, 4f);
            lbl.rectTransform.offsetMax = new Vector2(0f, -4f);

            var minusBtn = CreateButton("MinusBtn", row, "-", new Color(0.26f, 0.34f, 0.48f), 18, () => onDelta?.Invoke(-0.10f));
            var minRt = minusBtn.GetComponent<RectTransform>();
            minRt.anchoredPosition = new Vector2(-84f, 0f);
            minRt.sizeDelta = new Vector2(36f, 34f);

            // Interactive UnityEngine.UI.Slider
            var sliderGo = new GameObject("VolumeSlider", typeof(RectTransform), typeof(Slider));
            sliderGo.transform.SetParent(row, false);
            var sliderRt = sliderGo.GetComponent<RectTransform>();
            sliderRt.anchoredPosition = new Vector2(64f, 0f);
            sliderRt.sizeDelta = new Vector2(240f, 28f);

            Sprite roundedSprite = CardArtGenerator.GetRoundedPanelSprite();

            var bgGo = new GameObject("Background", typeof(RectTransform), typeof(Image));
            bgGo.transform.SetParent(sliderRt, false);
            var bgRt = bgGo.GetComponent<RectTransform>();
            bgRt.anchorMin = new Vector2(0f, 0.28f);
            bgRt.anchorMax = new Vector2(1f, 0.72f);
            bgRt.offsetMin = Vector2.zero;
            bgRt.offsetMax = Vector2.zero;
            var bgImg = bgGo.GetComponent<Image>();
            bgImg.sprite = roundedSprite;
            bgImg.type = Image.Type.Sliced;
            bgImg.color = new Color(0.05f, 0.08f, 0.14f, 1f);

            var fillAreaGo = new GameObject("Fill Area", typeof(RectTransform));
            fillAreaGo.transform.SetParent(sliderRt, false);
            var fillAreaRt = fillAreaGo.GetComponent<RectTransform>();
            fillAreaRt.anchorMin = new Vector2(0f, 0.28f);
            fillAreaRt.anchorMax = new Vector2(1f, 0.72f);
            fillAreaRt.offsetMin = new Vector2(4f, 0f);
            fillAreaRt.offsetMax = new Vector2(-4f, 0f);

            var fillGo = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            fillGo.transform.SetParent(fillAreaRt, false);
            var fillRt = fillGo.GetComponent<RectTransform>();
            fillRt.anchorMin = Vector2.zero;
            fillRt.anchorMax = Vector2.one;
            fillRt.offsetMin = Vector2.zero;
            fillRt.offsetMax = Vector2.zero;
            var fillImg = fillGo.GetComponent<Image>();
            fillImg.sprite = roundedSprite;
            fillImg.type = Image.Type.Sliced;
            fillImg.color = new Color(0.24f, 0.84f, 0.46f);

            var handleAreaGo = new GameObject("Handle Slide Area", typeof(RectTransform));
            handleAreaGo.transform.SetParent(sliderRt, false);
            var handleAreaRt = handleAreaGo.GetComponent<RectTransform>();
            handleAreaRt.anchorMin = Vector2.zero;
            handleAreaRt.anchorMax = Vector2.one;
            handleAreaRt.offsetMin = new Vector2(10f, 0f);
            handleAreaRt.offsetMax = new Vector2(-10f, 0f);

            var handleGo = new GameObject("Handle", typeof(RectTransform), typeof(Image));
            handleGo.transform.SetParent(handleAreaRt, false);
            var handleRt = handleGo.GetComponent<RectTransform>();
            handleRt.sizeDelta = new Vector2(20f, 26f);
            var handleImg = handleGo.GetComponent<Image>();
            handleImg.sprite = roundedSprite;
            handleImg.type = Image.Type.Sliced;
            handleImg.color = new Color(0.98f, 0.96f, 0.88f);
            AddOutline(handleGo, new Color(0.24f, 0.84f, 0.46f), 1.5f);

            slider = sliderGo.GetComponent<Slider>();
            slider.fillRect = fillRt;
            slider.handleRect = handleRt;
            slider.targetGraphic = handleImg;
            slider.direction = Slider.Direction.LeftToRight;
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.wholeNumbers = false;
            slider.onValueChanged.AddListener(val => onValueChanged?.Invoke(val));

            var plusBtn = CreateButton("PlusBtn", row, "+", new Color(0.22f, 0.56f, 0.86f), 18, () => onDelta?.Invoke(0.10f));
            var plRt = plusBtn.GetComponent<RectTransform>();
            plRt.anchoredPosition = new Vector2(212f, 0f);
            plRt.sizeDelta = new Vector2(36f, 34f);

            valueText = CreateText("ValTxt", row, "85%", 15, FontStyle.Bold, new Color(1.0f, 0.88f, 0.34f), TextAnchor.MiddleRight);
            valueText.rectTransform.anchorMin = new Vector2(0.86f, 0f);
            valueText.rectTransform.anchorMax = new Vector2(1f, 1f);
            valueText.rectTransform.offsetMin = Vector2.zero;
            valueText.rectTransform.offsetMax = new Vector2(-14f, 0f);
        }

        private AudioSettingsData GetWorkingAudioSettings()
        {
            if (PlayerInventory.Instance != null && PlayerInventory.Instance.AudioSettings != null)
            {
                return PlayerInventory.Instance.AudioSettings.Clone();
            }
            if (TeksAudioManager.Instance != null)
            {
                return TeksAudioManager.Instance.GetCurrentAudioSettings();
            }
            return new AudioSettingsData();
        }

        private void SetAudioVolume(int channel, float value)
        {
            var settings = GetWorkingAudioSettings();
            float clamped = Mathf.Clamp01(value);
            if (channel == 0) settings.MasterVolume = clamped;
            else if (channel == 1) settings.BgmVolume = clamped;
            else settings.SfxVolume = clamped;

            ApplyAndSaveAudioSettings(settings);
        }

        private void AdjustAudioVolume(int channel, float delta)
        {
            var settings = GetWorkingAudioSettings();
            if (channel == 0) settings.MasterVolume = Mathf.Clamp01(Mathf.Round((settings.MasterVolume + delta) * 10f) / 10f);
            else if (channel == 1) settings.BgmVolume = Mathf.Clamp01(Mathf.Round((settings.BgmVolume + delta) * 10f) / 10f);
            else settings.SfxVolume = Mathf.Clamp01(Mathf.Round((settings.SfxVolume + delta) * 10f) / 10f);

            ApplyAndSaveAudioSettings(settings);
        }

        private void ApplyAndSaveAudioSettings(AudioSettingsData settings)
        {
            if (settings == null) return;
            settings.Clamp();
            if (PlayerInventory.Instance != null)
            {
                PlayerInventory.Instance.UpdateAudioSettings(settings);
            }
            else if (TeksAudioManager.Instance != null)
            {
                TeksAudioManager.Instance.ApplyAudioSettings(settings);
            }
            RefreshSettingsModal();
        }

        private void RefreshSettingsModal()
        {
            var s = GetWorkingAudioSettings();
            if (_settingsMasterValText != null) _settingsMasterValText.text = $"{Mathf.RoundToInt(s.MasterVolume * 100f)}%";
            if (_settingsMasterSlider != null) _settingsMasterSlider.SetValueWithoutNotify(s.MasterVolume);

            if (_settingsBgmValText != null) _settingsBgmValText.text = $"{Mathf.RoundToInt(s.BgmVolume * 100f)}%";
            if (_settingsBgmSlider != null) _settingsBgmSlider.SetValueWithoutNotify(s.BgmVolume);

            if (_settingsSfxValText != null) _settingsSfxValText.text = $"{Mathf.RoundToInt(s.SfxVolume * 100f)}%";
            if (_settingsSfxSlider != null) _settingsSfxSlider.SetValueWithoutNotify(s.SfxVolume);

            if (_settingsMuteBtnText != null)
            {
                _settingsMuteBtnText.text = s.IsMuted ? "AUDIO: MUTED (CLICK TO UNMUTE)" : "AUDIO: ACTIVE (CLICK TO MUTE)";
            }
            if (_settingsMuteBtnImg != null)
            {
                _settingsMuteBtnImg.color = s.IsMuted ? new Color(0.76f, 0.24f, 0.24f) : new Color(0.18f, 0.64f, 0.36f);
            }

            if (_settingsFullscreenBtnText != null)
            {
                _settingsFullscreenBtnText.text = s.IsFullscreen ? "DISPLAY: FULLSCREEN" : "DISPLAY: WINDOWED";
            }
            if (_settingsFullscreenBtnImg != null)
            {
                _settingsFullscreenBtnImg.color = s.IsFullscreen ? new Color(0.20f, 0.50f, 0.84f) : new Color(0.32f, 0.38f, 0.52f);
            }

            bool showGameMenu = !_openedSubModalFromStartScreen && (_startScreenRoot == null || !_startScreenRoot.activeSelf);
            if (_settingsGameMenuBtn != null)
            {
                _settingsGameMenuBtn.SetActive(showGameMenu);
            }
            if (_settingsDoneBtnRt != null)
            {
                _settingsDoneBtnRt.anchoredPosition = new Vector2(showGameMenu ? 128f : 0f, -196f);
            }
        }

        private void CloseSettingsModal()
        {
            if (_settingsModal != null) _settingsModal.SetActive(false);
            if (_openedSettingsFromPause)
            {
                _openedSettingsFromPause = false;
                if (_pauseModal != null) _pauseModal.SetActive(true);
                SyncPlayerMovementLock();
                return;
            }
            CloseAllModals();
        }

        // =====================================================================
        // 7. HIDDEN CARD REVEAL CELEBRATION MODAL & WORLD EVENT HANDLERS
        // =====================================================================

        private void CreateHiddenCardRevealModal()
        {
            _hiddenCardRevealModal = CreateModalBackdrop("HiddenCardRevealModal", new Vector2(580f, 490f), out RectTransform window);

            var title = CreateText("RevealHeader", window, "SECRET TEKS CARD DISCOVERED!", 24, FontStyle.Bold, new Color(1.0f, 0.86f, 0.24f), TextAnchor.MiddleCenter);
            title.rectTransform.anchorMin = new Vector2(0f, 1f);
            title.rectTransform.anchorMax = new Vector2(1f, 1f);
            title.rectTransform.offsetMin = new Vector2(18f, -50f);
            title.rectTransform.offsetMax = new Vector2(-18f, -12f);

            _hiddenRevealSpotText = CreateText("RevealSpot", window, "Found at: Behind Player's House", 15, FontStyle.Italic, new Color(0.78f, 0.92f, 1.0f), TextAnchor.MiddleCenter);
            _hiddenRevealSpotText.rectTransform.anchorMin = new Vector2(0f, 1f);
            _hiddenRevealSpotText.rectTransform.anchorMax = new Vector2(1f, 1f);
            _hiddenRevealSpotText.rectTransform.offsetMin = new Vector2(18f, -78f);
            _hiddenRevealSpotText.rectTransform.offsetMax = new Vector2(-18f, -48f);

            var cardFrame = CreateRoundedPanel("RevealCardFrame", window, new Color(1.0f, 0.78f, 0.22f), new Vector2(162f, 224f));
            cardFrame.anchoredPosition = new Vector2(0f, 34f);
            _hiddenRevealCardFrame = cardFrame.GetComponent<Image>();

            var inner = CreateRoundedPanel("Inner", cardFrame, new Color(0.08f, 0.10f, 0.16f), Vector2.zero);
            StretchFull(inner, 5f);

            _hiddenRevealCardArt = CreateImage("Art", inner, null);
            StretchFull(_hiddenRevealCardArt.rectTransform, 4f);

            _hiddenRevealCardNameText = CreateText("RevealCardName", window, "SARIMANOK", 22, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            _hiddenRevealCardNameText.rectTransform.anchoredPosition = new Vector2(0f, -106f);
            _hiddenRevealCardNameText.rectTransform.sizeDelta = new Vector2(520f, 30f);

            _hiddenRevealMetaText = CreateText("RevealMeta", window, "Legendary  •  Filipino Mythology", 15, FontStyle.Bold, new Color(1.0f, 0.84f, 0.32f), TextAnchor.MiddleCenter);
            _hiddenRevealMetaText.rectTransform.anchoredPosition = new Vector2(0f, -132f);
            _hiddenRevealMetaText.rectTransform.sizeDelta = new Vector2(520f, 26f);

            _hiddenRevealBonusText = CreateText("RevealBonus", window, "+50 Barya Coins  |  +5 Gems  |  Hidden Cards: 1 / 12", 15, FontStyle.Bold, new Color(0.45f, 0.98f, 0.58f), TextAnchor.MiddleCenter);
            _hiddenRevealBonusText.rectTransform.anchoredPosition = new Vector2(0f, -160f);
            _hiddenRevealBonusText.rectTransform.sizeDelta = new Vector2(540f, 26f);

            var okBtn = CreateButton("CloseRevealBtn", window, "AWESOME! KEEP EXPLORING", new Color(0.18f, 0.74f, 0.34f), 17, () =>
            {
                _hiddenCardRevealModal.SetActive(false);
                SyncPlayerMovementLock();
            });
            var okRt = okBtn.GetComponent<RectTransform>();
            okRt.anchoredPosition = new Vector2(0f, -206f);
            okRt.sizeDelta = new Vector2(300f, 46f);

            _hiddenCardRevealModal.SetActive(false);
        }

        private void HandleHiddenCardCollected(HiddenCardCollectible collectible, TeksCardDefinition card, int coinBonus, int gemBonus)
        {
            var inv = PlayerInventory.Instance;
            int foundCount = inv != null ? inv.CountDiscoveredHiddenCards() : 1;
            int totalCount = BarangayCourtBuilder.Instance != null ? BarangayCourtBuilder.Instance.GetTotalHiddenCardCount() : 12;

            if (card != null && _hiddenCardRevealModal != null)
            {
                Color rCol = TeksDatabase.GetRarityColor(card.Rarity);
                if (_hiddenRevealCardFrame != null) _hiddenRevealCardFrame.color = rCol;
                if (_hiddenRevealCardArt != null) _hiddenRevealCardArt.sprite = CardArtGenerator.GetCardPortraitSprite(card, 1);
                if (_hiddenRevealSpotText != null)
                {
                    string spot = collectible != null ? collectible.SpotLabel : "Barangay Secret Spot";
                    string area = collectible != null ? BarangayCourtBuilder.GetAreaDisplayName(collectible.AreaId) : "Barangay";
                    _hiddenRevealSpotText.text = $"Found at: {spot} ({area})";
                }
                if (_hiddenRevealCardNameText != null) _hiddenRevealCardNameText.text = card.Name.ToUpper();
                if (_hiddenRevealMetaText != null)
                {
                    _hiddenRevealMetaText.text = $"{TeksDatabase.GetRarityName(card.Rarity)}  •  {TeksDatabase.GetCategoryName(card.Category)}";
                    _hiddenRevealMetaText.color = rCol;
                }
                if (_hiddenRevealBonusText != null)
                {
                    _hiddenRevealBonusText.text = $"+{coinBonus} Barya Coins   |   +{gemBonus} Gems   |   Hidden Cards: {foundCount} / {totalCount}";
                }

                _hiddenCardRevealModal.SetActive(true);
                SyncPlayerMovementLock();
            }

            string cardTitle = card != null ? card.Name : "Hidden Teks Card";
            ShowToast($"Found Hidden Card: {cardTitle}! (+{coinBonus} Coins, +{gemBonus} Gems) [{foundCount}/{totalCount}]");
            RefreshAllUI();
        }

        private void HandleLockedGateInteracted(AreaGateBarrier gate)
        {
            if (gate == null) return;
            TeksAudioManager.Instance?.PlayUiClick();
            ShowToast($"LOCKED ({gate.GateTitle}): {gate.UnlockHint}");
        }

        private void HandleAreaUnlocked(BarangayAreaId areaId)
        {
            TeksAudioManager.Instance?.PlayWinFanfare();
            BarangayCourtBuilder.Instance?.RefreshAreaGates();
            ShowToast($"NEW AREA UNLOCKED: {BarangayCourtBuilder.GetAreaDisplayName(areaId)}! Gate barriers opened!");
            RefreshAllUI();
        }

        private void HandleAreasChanged()
        {
            BarangayCourtBuilder.Instance?.RefreshAreaGates();
            if (_modesModal != null && _modesModal.activeSelf) PopulateModesModal();
            if (_profileModal != null && _profileModal.activeSelf) PopulateProfileModal();
        }

        private void HandleAudioSettingsChanged(AudioSettingsData settings)
        {
            if (_settingsModal != null && _settingsModal.activeSelf) RefreshSettingsModal();
        }

        private void HandleGameModeStateChanged()
        {
            if (_modesModal != null && _modesModal.activeSelf) PopulateModesModal();
        }

        private void HandleGameModeCompleted(GameModeType mode, bool succeeded, string summary, int bonusCoins, int bonusGems)
        {
            if (!string.IsNullOrEmpty(summary))
            {
                ShowToast(summary);
            }
            RefreshAllUI();
        }

        // =====================================================================
        // 8. CENTRAL MODAL MANAGEMENT, ESCAPE ROUTING & MOVEMENT LOCK
        // =====================================================================

        private void HandleEscapePressed()
        {
            if (_exitConfirmModal != null && _exitConfirmModal.activeSelf)
            {
                _exitConfirmModal.SetActive(false);
                SyncPlayerMovementLock();
                return;
            }

            var mm = TeksMatchManager.Instance;
            if (mm != null && mm.State != MatchState.Idle)
            {
                if (mm.State == MatchState.WagerScreen)
                {
                    if (_cardPickerModal != null && _cardPickerModal.activeSelf)
                    {
                        CloseCardPickerModal();
                        return;
                    }
                    CloseCardPickerModal();
                    if (_wagerModal != null) _wagerModal.SetActive(false);
                    mm.CancelChallenge();
                    SyncPlayerMovementLock();
                }
                return;
            }

            if (_hiddenCardRevealModal != null && _hiddenCardRevealModal.activeSelf)
            {
                _hiddenCardRevealModal.SetActive(false);
                SyncPlayerMovementLock();
                return;
            }

            if (_settingsModal != null && _settingsModal.activeSelf && _openedSettingsFromPause)
            {
                _settingsModal.SetActive(false);
                _openedSettingsFromPause = false;
                if (_pauseModal != null) _pauseModal.SetActive(true);
                SyncPlayerMovementLock();
                return;
            }

            if (_howToPlayModal != null && _howToPlayModal.activeSelf && _openedHowToPlayFromPause)
            {
                CloseHowToPlayModal();
                return;
            }

            if (IsAnySubModalOpen())
            {
                CloseAllModals();
                return;
            }

            if (_startScreenRoot != null && _startScreenRoot.activeSelf)
            {
                return;
            }

            TogglePauseModal();
        }

        private bool IsAnySubModalOpen()
        {
            return (_inventoryModal != null && _inventoryModal.activeSelf) ||
                   (_shopModal != null && _shopModal.activeSelf) ||
                   (_questsModal != null && _questsModal.activeSelf) ||
                   (_modesModal != null && _modesModal.activeSelf) ||
                   (_pauseModal != null && _pauseModal.activeSelf) ||
                   (_settingsModal != null && _settingsModal.activeSelf) ||
                   (_profileModal != null && _profileModal.activeSelf) ||
                   (_hiddenCardRevealModal != null && _hiddenCardRevealModal.activeSelf) ||
                   (_exitConfirmModal != null && _exitConfirmModal.activeSelf) ||
                   (_cardPickerModal != null && _cardPickerModal.activeSelf) ||
                   (_characterSelectModal != null && _characterSelectModal.activeSelf) ||
                   (_howToPlayModal != null && _howToPlayModal.activeSelf);
        }

        private void CloseAllModals()
        {
            _openedSettingsFromPause = false;
            _openedHowToPlayFromPause = false;
            CloseSellConfirmModal();
            CloseCardPickerModal();

            if (_inventoryModal != null) _inventoryModal.SetActive(false);
            if (_shopModal != null) _shopModal.SetActive(false);
            if (_questsModal != null) _questsModal.SetActive(false);
            if (_modesModal != null) _modesModal.SetActive(false);
            if (_pauseModal != null) _pauseModal.SetActive(false);
            if (_settingsModal != null) _settingsModal.SetActive(false);
            if (_profileModal != null) _profileModal.SetActive(false);
            if (_hiddenCardRevealModal != null) _hiddenCardRevealModal.SetActive(false);
            if (_exitConfirmModal != null) _exitConfirmModal.SetActive(false);
            if (_characterSelectModal != null) _characterSelectModal.SetActive(false);
            if (_howToPlayModal != null) _howToPlayModal.SetActive(false);

            if (_openedSubModalFromStartScreen)
            {
                _openedSubModalFromStartScreen = false;
                if (_startScreenRoot != null) _startScreenRoot.SetActive(true);
                RefreshTitlePlayerStrip();
                if (Camera.main != null)
                {
                    var camFollow = Camera.main.GetComponent<CameraFollowController>();
                    if (camFollow != null) camFollow.IsTitleCameraActive = true;
                }
            }

            SyncPlayerMovementLock();
        }

        private bool IsAnyModalOpen()
        {
            return (_startScreenRoot != null && _startScreenRoot.activeSelf) ||
                   (_wagerModal != null && _wagerModal.activeSelf) ||
                   IsAnySubModalOpen();
        }

        private void SyncPlayerMovementLock()
        {
            bool inMatch = TeksMatchManager.Instance != null && TeksMatchManager.Instance.State != MatchState.Idle;
            bool modalOpen = IsAnyModalOpen();
            bool onTitleFlow = (_startScreenRoot != null && _startScreenRoot.activeSelf) || _openedSubModalFromStartScreen;
            if (_gameplayHudRoot != null)
            {
                _gameplayHudRoot.SetActive(!onTitleFlow);
            }
            if (_missionTrackerPanel != null)
            {
                _missionTrackerPanel.SetActive(!inMatch && !modalOpen);
            }
            if (PlayerController.Instance != null)
            {
                PlayerController.Instance.MovementLocked = inMatch || modalOpen;
            }
        }
    }
}
