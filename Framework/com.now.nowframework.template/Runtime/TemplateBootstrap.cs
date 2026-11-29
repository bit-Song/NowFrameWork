using System.Threading;
using Cysharp.Threading.Tasks;
using NowFrameWork.Boot;
using NowFrameWork.UI;
using UnityEngine;

namespace Game
{
    /// <summary>模板入口：绑定 GameEntry，可选在 Boot 完成后打开一个面板。</summary>
    public sealed class TemplateBootstrap : MonoBehaviour, IBootEntry
    {
        [SerializeField] int _openPanelId;
        [SerializeField] bool _openOnStart = true;

        GameEntry.Binding _binding;

        public async UniTask EnterAsync(BootContext context, CancellationToken ct)
        {
            _binding = GameEntry.Bind(context);

            if (!_openOnStart || _openPanelId <= 0) return;

            if (!GameEntry.HasUI)
            {
                Debug.LogWarning("[Template] BootFlow 未配置 UiCatalog，跳过打开面板。");
                return;
            }

            await GameEntry.OpenPanelAsync(_openPanelId, null, ct);
        }

        public UniTask ExitAsync()
        {
            _binding?.BeginStopping();
            _binding?.Dispose();
            _binding = null;
            return UniTask.CompletedTask;
        }
    }
}
