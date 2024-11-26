using CasamentoModulos.Services;

namespace CasamentoModulos.Commom.Extensions;

public static class AppExtensions
{
    public static WebApplication UseArchitectures(this WebApplication app)
    {
        app.UseSwagger();
        app.UseSwaggerUI();
        //app.UseHttpsRedirection();
        app.UseMiddleware<LoggingMiddleware>();
        app.UseAuthentication();
        app.UseAuthorization();

        return app;
    }
}
