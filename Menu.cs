namespace FBrestore.Menu
{
    public class MenuFb
    {
        private const string Laranja = "\x1b[38;2;255;140;0m";
        private const string Reset = "\x1b[0m";

        private const string Logo = """



                                          ..
              ..                            ..
            ..          ....--      ..        ..
            --      ##--------mm              --
          --        --------------            ----
          --                --------          ----
          ::              ::::::::mm          ::::
          ::          ::::::::::::            ::::
          ++--      ++++++++++++--          ++++++
          ++++    ++++++++++++++            ++++++
          mmmm    ++++++++++++++        ##++++++++
            mmmm  mmmmmmmmmmmmmmmmmmmmmmmmmmmmmm
            mmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmm
              MMMMMMMMMMMMMMMMMMMMMMMMMMMMMMM
                MM##MMMMMMMMMMMMMMMMMMMMMMMM
                  MMMMMMMMMMMMMMMMMMMMMMMM
                        @@@@@@@@@@@@@@

                  _-° F I R E B I R D °-_
        """;

        public int PrintFirebird(params string[] painel)
        {
            string[] linhasLogo = Logo.Replace("\r\n", "\n").Split('\n');
            string[] linhasPainel = string.Join("\n", painel)
                .Replace("\r\n", "\n")
                .Split('\n');

            int larguraLogo = 0;

            foreach (string linha in linhasLogo)
            {
                larguraLogo = Math.Max(larguraLogo, linha.Length);
            }

            int altura = Math.Max(linhasLogo.Length, linhasPainel.Length);

            for (int i = 0; i < altura; i++)
            {
                string esquerda = i < linhasLogo.Length ? linhasLogo[i] : "";
                string direita = i < linhasPainel.Length ? linhasPainel[i] : "";

                Console.Write(Laranja + esquerda + Reset);

                if (direita.Length > 0)
                {
                    Console.Write(new string(' ', larguraLogo - esquerda.Length + 4));
                    Console.Write(direita);
                }

                Console.WriteLine();
            }

            Console.WriteLine();
            return larguraLogo + 4;
        }
    }
}