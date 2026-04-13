using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;


public class RadialTunnelBlurFeature : ScriptableRendererFeature
{
    class BlurPass : ScriptableRenderPass
    {
        public Material blurMaterial;
        private RenderTargetIdentifier source;
        private RenderTargetHandle tempTexture;

        public void Setup(RenderTargetIdentifier source)
        {
            this.source = source;
        }

        public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
        {
            if (blurMaterial == null)
                return;

            CommandBuffer cmd = CommandBufferPool.Get("BlurPass");

            RenderTextureDescriptor desc = renderingData.cameraData.cameraTargetDescriptor;
            desc.depthBufferBits = 0;

            cmd.GetTemporaryRT(tempTexture.id, desc);
            // Blit source to temp with blur material
            Blit(cmd, source, tempTexture.Identifier(), blurMaterial);
            // Blit back to screen
            Blit(cmd, tempTexture.Identifier(), source);

            context.ExecuteCommandBuffer(cmd);
            CommandBufferPool.Release(cmd);
        }

        public override void FrameCleanup(CommandBuffer cmd)
        {
            if (tempTexture != RenderTargetHandle.CameraTarget)
                cmd.ReleaseTemporaryRT(tempTexture.id);
        }
    }

    [System.Serializable]
    public class Settings
    {
        public Material blurMaterial = null;
    }

    public Settings settings = new Settings();
    private BlurPass blurPass;

    public override void Create()
    {
        blurPass = new BlurPass();
        blurPass.renderPassEvent = RenderPassEvent.AfterRendering;
    }

    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        blurPass.blurMaterial = settings.blurMaterial;
        //blurPass.Setup(renderer.cameraColorTarget);
        var cameraTarget = renderingData.cameraData.renderer.cameraColorTargetHandle;
        blurPass.Setup(cameraTarget);

        renderer.EnqueuePass(blurPass);
    }
}
