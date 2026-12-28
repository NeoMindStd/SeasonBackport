using System;
using DG.Tweening;
using SPTushonka.SeasonBackport.Screens.Passes;
using SPTushonka.SeasonBackport.Screens.Prefabs;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.Seasons;

internal sealed class BattlePassListItem
{
    private const string Prefix = "|BattlePassListItem.";
    private const string SelectedTooltipKey = "UI/BattlePass/List/SelectedTooltip";
    private const string CompletedTooltipKey = "UI/BattlePass/List/CompletedTooltip";
    private const float BadgeIconIdleAlpha = 0.5f;
    private const float HoverArtScale = 1.05f;
    private const float HoverDuration = 0.2f;

    private static readonly Color _artIdleColor = new(0.8f, 0.8f, 0.8f, 1f);

    private readonly BattlePassDescriptor _descriptor;
    private readonly GameObject _root;
    private readonly Action<BattlePassListCardData> _onClicked;
    private readonly Image _art;
    private readonly Image _hoverFrame;
    private readonly Image _hoverGlow;
    private readonly GameObject _newBadge;
    private readonly GameObject _progressBadge;
    private readonly Image _progressPlate;
    private readonly Sprite _progressPlateSprite;
    private readonly Sprite _progressPlateHoverSprite;
    private readonly Image[] _badgeIcons;
    private readonly TextMeshProUGUI _progressText;
    private readonly GameObject _selectedIcon;
    private readonly GameObject _completedIcon;
    private readonly HoverTooltipAreaBattlepass _badgeTooltip;
    private readonly CanvasGroup _playFooter;

    private BattlePassListCardData _card;
    private bool _hovered;

    public BattlePassListItem(string battlePassId, Transform parent, Action<BattlePassListCardData> onClicked)
    {
        _descriptor = BattlePassCatalog.Get(battlePassId);
        var root = PassAssets.List.Create(_descriptor.ListItem, parent);
        _root = root;
        _onClicked = onClicked;

        var links = root.GetComponent<PrefabLinks>();
        _art = links.Find<Image>(Prefix + "_art");
        _hoverFrame = links.Find<Image>(Prefix + "_hoverFrame");
        _hoverGlow = links.Find<Image>(Prefix + "_hoverGlow");
        _newBadge = links.Find<GameObject>(Prefix + "_newBadge");
        _progressBadge = links.Find<GameObject>(Prefix + "_progressBadge");
        _progressPlate = links.Find<Image>(Prefix + "_progressPlate");
        _progressPlateSprite = links.Find<Sprite>(Prefix + "_progressPlateSprite");
        _progressPlateHoverSprite = links.Find<Sprite>(Prefix + "_progressPlateHoverSprite");
        _progressText = links.Find<TextMeshProUGUI>(Prefix + "_progressText");
        _selectedIcon = links.Find<GameObject>(Prefix + "_selectedIcon");
        _completedIcon = links.Find<GameObject>(Prefix + "_completedIcon");
        _badgeTooltip = HoverTooltipAreaBattlepass.Replace(links.Find<HoverTooltipArea>(Prefix + "_badgeTooltip"));
        _playFooter = links.Find<CanvasGroup>(Prefix + "_playFooter");
        _badgeIcons =
        [
            links.Find<Image>(Prefix + "_badgeIcons[0]"),
            links.Find<Image>(Prefix + "_badgeIcons[1]"),
            links.Find<Image>(Prefix + "_badgeIcons[2]"),
        ];

        links.Find<Image>(Prefix + "_lockedArt").gameObject.SetActive(false);
        links.Find<GameObject>(Prefix + "_lockIcon").SetActive(false);
        links.Find<CanvasGroup>(Prefix + "_buyFooter").gameObject.SetActive(false);
        _playFooter.gameObject.SetActive(true);

        root.AddComponent<HoverTrigger>().Init(new Action<PointerEventData>(OnPointerEnter), new Action<PointerEventData>(OnPointerExit));
        root.AddComponent<ClickTrigger>().Init(new Action<PointerEventData>(OnPointerClick));
    }

    public void Show(BattlePassListCardData card)
    {
        _card = card;
        _root.SetActive(true);
        UpdateView();
        ApplyHover(false);
    }

    public void Close()
    {
        KillTweens();
        _hovered = false;
        _art.rectTransform.localScale = Vector3.one;
        _root.SetActive(false);
    }

    private void OnPointerEnter(PointerEventData eventData)
    {
        _hovered = true;
        ApplyHover(true);
        PassSounds.Play(_descriptor.CardHoverSound);
    }

    private void OnPointerExit(PointerEventData eventData)
    {
        _hovered = false;
        ApplyHover(true);
    }

    private void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left)
        {
            return;
        }

        PassSounds.Play(_descriptor.CardClickSound);
        _onClicked(_card);
    }

    private void UpdateView()
    {
        var status = _card.Status;
        _newBadge.SetActive(status == EBattlePassCardStatus.New);
        _progressBadge.SetActive(status != EBattlePassCardStatus.New);
        _progressText.text = $"{_card.Completed:00} / {_card.Total:00}";
        _progressText.gameObject.SetActive(_card.HasProgressCount);
        _selectedIcon.SetActive(status == EBattlePassCardStatus.Active);
        _completedIcon.SetActive(status == EBattlePassCardStatus.Completed);
        _progressPlate.enabled = status != EBattlePassCardStatus.InProgress;

        var tooltip = GetTooltipKey(status);
        _badgeTooltip.enabled = tooltip != null;
        if (tooltip != null)
        {
            _badgeTooltip.SetMessageText(tooltip);
        }
    }

    private static string GetTooltipKey(EBattlePassCardStatus status)
    {
        return status switch
        {
            EBattlePassCardStatus.Active => SelectedTooltipKey,
            EBattlePassCardStatus.Completed => CompletedTooltipKey,
            _ => null,
        };
    }

    private void ApplyHover(bool animate)
    {
        KillTweens();
        var time = animate ? HoverDuration : 0f;
        var alpha = _hovered ? 1f : 0f;
        var badgeAlpha = _hovered ? 1f : BadgeIconIdleAlpha;

        _art.rectTransform.DOScale(_hovered ? HoverArtScale : 1f, time);
        _art.DOColor(_hovered ? Color.white : _artIdleColor, time);
        _progressPlate.sprite = _hovered ? _progressPlateHoverSprite : _progressPlateSprite;
        _hoverFrame.DOFade(alpha, time);
        _hoverGlow.DOFade(badgeAlpha, time);
        foreach (var icon in _badgeIcons)
        {
            icon.DOFade(badgeAlpha, time);
        }

        _playFooter.blocksRaycasts = _hovered;
        _playFooter.DOFade(alpha, time);
    }

    private void KillTweens()
    {
        _art.rectTransform.DOKill();
        _art.DOKill();
        _hoverFrame.DOKill();
        _hoverGlow.DOKill();
        _playFooter.DOKill();
        foreach (var icon in _badgeIcons)
        {
            icon.DOKill();
        }
    }
}
