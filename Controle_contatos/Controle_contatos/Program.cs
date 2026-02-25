// Esta linha faz referência ao namespace 'Dados' no projeto 'Controle_contatos', que provavelmente inclui arquivos como BancoContext.cs. A função dessa referência é importar classes e tipos definidos nesse namespace, permitindo o uso de entidades como BancoContext no código atual.
using Controle_contatos.Dados;
using Controle_contatos.Repositorio;
using Microsoft.AspNetCore.Mvc.Razor.RuntimeCompilation;
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);
// Add services to the container.
if (builder.Environment.IsDevelopment())
{
    builder.Services.AddControllersWithViews()
        .AddRazorRuntimeCompilation();
   
}
else
{
    builder.Services.AddControllersWithViews();
}
// Esta linha faz referência ao arquivo BancoContext.cs (provavelmente localizado no namespace Controle_contatos.Dados), que define a classe BancoContext para o contexto do banco de dados. A função dessa referência é registrar o DbContext no contêiner de injeção de dependência, configurando a conexão com o SQL Server.
builder.Services.AddEntityFrameworkSqlServer()
    .AddDbContext<BancoContext>(o => o.UseSqlServer(builder.Configuration.GetConnectionString("DataBase")));
builder.Services.AddScoped<IContatoRepositorio, ContatoRepositorio>();     
// "AddEntityFrameworkSqlServer" importa o que é necessário para usar o sql server
// "<BancoContext>(o => o.UseSqlServer(builder.Configuration.GetConnectionString("DataBase")))" faz a conexão com o banco de dados
// "GetConnectionString" ConnectionString é o nome de uma das chaves pai do arquivo json onde contém os dados necessários para o banco de dados
// Esta linha faz referência ao arquivo appsettings.json (ou appsettings.Development.json em ambiente de desenvolvimento), que contém a seção de ConnectionStrings. A função dessa referência é recuperar a string de conexão nomeada "DataBase" para configurar o acesso ao banco de dados SQL Server.
// ""DataBase"" chave json que contém dados necessários para conectar-se com o sql server e está localizada no arquivo "appsettings.json"
var app = builder.Build();
// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    // Esta linha faz referência ao arquivo HomeController.cs (no diretório Controllers), que contém o controlador HomeController com a ação Error, e ao arquivo Error.cshtml (no diretório Views/Home), que é a view associada. A função dessa referência é configurar o manipulador de exceções para redirecionar para a página de erro personalizada em ambientes de produção.
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();
// Esta linha faz referência ao arquivo HomeController.cs (no diretório Controllers), que contém o controlador HomeController com a ação Index, e ao arquivo Index.cshtml (no diretório Views/Home), que é a view associada. A função dessa referência é definir a rota padrão da aplicação, direcionando requisições iniciais para o controlador e ação especificados.
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.Run();
