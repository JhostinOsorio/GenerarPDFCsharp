using RazorLight;

namespace ProyectoGeneracionPdf.Services;

public class RazorService
{
    private RazorLightEngine _engine;

    public RazorService()
    {
        _engine = new RazorLightEngineBuilder()
            .UseFileSystemProject(Directory.GetCurrentDirectory())
            .UseMemoryCachingProvider()
            .Build();
    }

    public async Task<string> RenderAsync<T>(string templatePath, T model)
    {
        return await _engine.CompileRenderAsync(templatePath, model);
    }
}