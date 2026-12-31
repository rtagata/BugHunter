// Passo 21
namespace BugHunter.Api;

// Estilo visual compartilhado das paginas do painel, tema escuro.
public static class Estilo
{
    // CSS comum da fila e do detalhe.
    public const string Css = """
          * { box-sizing: border-box; margin: 0; }
          body { font-family: 'Segoe UI', system-ui, sans-serif;
                 background: #0f1115; color: #e6e8ec; padding: 40px 24px; }
          .wrap { max-width: 1100px; margin: 0 auto; }
          h1 { font-size: 34px; letter-spacing: -0.5px; }
          h1 span { color: #f5b301; }
          .sub { color: #9aa3b2; margin-bottom: 28px; }
          .cartoes { display: grid; grid-template-columns: repeat(3, 1fr);
                     gap: 16px; margin-bottom: 28px; }
          .cartao { background: #171a21; border: 1px solid #242936;
                    border-radius: 14px; padding: 20px; }
          .cartao .numero { font-size: 36px; font-weight: 700; }
          .cartao .rotulo { color: #9aa3b2; margin-top: 4px; }
          .cartao.vermelho { border-top: 3px solid #e5484d; }
          .cartao.amarelo { border-top: 3px solid #f5b301; }
          .cartao.verde { border-top: 3px solid #30a46c; }
          table { width: 100%; border-collapse: collapse; background: #171a21;
                  border: 1px solid #242936; border-radius: 14px;
                  overflow: hidden; }
          th { text-align: left; color: #9aa3b2; font-weight: 600;
               font-size: 13px; text-transform: uppercase;
               letter-spacing: 0.6px; padding: 14px 16px;
               border-bottom: 1px solid #242936; }
          td { padding: 14px 16px; border-bottom: 1px solid #1e222c;
               vertical-align: middle; }
          tr:last-child td { border-bottom: none; }
          tr:hover td { background: #1b1f28; }
          .bandeira { display: inline-block; width: 12px; height: 12px;
                      border-radius: 50%; }
          .bandeira.vermelho { background: #e5484d; }
          .bandeira.amarelo { background: #f5b301; }
          .bandeira.verde { background: #30a46c; }
          .repo { font-weight: 600; }
          .mono { font-family: Consolas, monospace; color: #9aa3b2;
                  font-size: 14px; }
          .regra { background: #242936; border-radius: 999px;
                   padding: 3px 10px; font-size: 13px;
                   font-family: Consolas, monospace; }
          .gravidade { display: inline-block; min-width: 26px;
                       text-align: center; border-radius: 8px;
                       padding: 2px 0; font-weight: 700; }
          .g5, .g4 { background: #e5484d; color: #fff; }
          .g3 { background: #f5b301; color: #111; }
          .g2, .g1 { background: #242936; color: #e6e8ec; }
          .ver { background: #242936; color: #e6e8ec; border-radius: 8px;
                 padding: 6px 12px; text-decoration: none; font-weight: 600;
                 white-space: nowrap; }
          .diff { display: grid; grid-template-columns: 1fr 1fr; gap: 16px;
                  margin-bottom: 24px; }
          .lado { background: #171a21; border: 1px solid #242936;
                  border-radius: 14px; padding: 18px; }
          .lado.antes { border-top: 3px solid #e5484d; }
          .lado.depois { border-top: 3px solid #30a46c; }
          .lado h2 { font-size: 15px; text-transform: uppercase;
                     letter-spacing: 0.6px; color: #9aa3b2; margin-bottom: 12px; }
          pre { font-family: Consolas, monospace; font-size: 14px;
                white-space: pre-wrap; line-height: 1.6; }
          .acoes form { display: inline-block; margin-right: 10px; }
          button { border: 1px solid #242936; border-radius: 10px;
                   padding: 12px 22px; cursor: pointer; font-weight: 700;
                   font-size: 15px; }
          .aprovar { background: #30a46c; color: #fff; }
          .reprovar { background: #242936; color: #f5b301; }
          footer { color: #6b7280; margin-top: 20px; font-size: 13px; }
          a { color: #9aa3b2; }
        """;
}
