using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Prova001
{
    internal class AutomatoFinitoDeterministico
    {
        private Dictionary<string, Estado> TabelaDeTransicao;

        public AutomatoFinitoDeterministico()
        {
            TabelaDeTransicao = new Dictionary<string, Estado>();

            
            // Aceita como primeiro símbolo: '_' ou letra (a-z / A-Z)
            Estado q0 = new Estado(false);

            // Transição por '_'
            q0.AdicionarTransicao('_', "q1");

            // Transições por letras a-z e A-Z
            for (char c = 'a'; c <= 'z'; c++)
                q0.AdicionarTransicao(c, "q1");
            for (char c = 'A'; c <= 'Z'; c++)
                q0.AdicionarTransicao(c, "q1");

            TabelaDeTransicao.Add("q0", q0);

            
            // Aceita como símbolo seguinte: '_', letra ou dígito (0-9)
            Estado q1 = new Estado(true);

            // Transição por '_'
            q1.AdicionarTransicao('_', "q1");

            // Transições por letras a-z e A-Z
            for (char c = 'a'; c <= 'z'; c++)
                q1.AdicionarTransicao(c, "q1");
            for (char c = 'A'; c <= 'Z'; c++)
                q1.AdicionarTransicao(c, "q1");

            // Transições por dígitos 0-9
            for (char c = '0'; c <= '9'; c++)
                q1.AdicionarTransicao(c, "q1");

            TabelaDeTransicao.Add("q1", q1);

             
             
            // Qualquer símbolo aqui permanece no estado morto
            Estado q2 = new Estado(false);
            TabelaDeTransicao.Add("q2", q2);
        }

        // Método principal de reconhecimento
        public bool Reconhecer(string palavra, ListBox log)
        {
            string estadoAtual = "q0"; // estado inicial

            log.Items.Add("*** Fita = " + palavra);

            int tamanho = palavra.Length;
            char[] charEntrada = palavra.ToCharArray();

            for (int indice = 0; indice < tamanho; indice++)
            {
                // Mostra o passo no log
                log.Items.Add("Estado Atual = " + estadoAtual
                    + "-- Símbolo Lido = " + charEntrada[indice]
                    + "--> vai para ");

                // Obtém o próximo estado
                string proximoEstado = TabelaDeTransicao[estadoAtual]
                                          .ObterProximoEstado(charEntrada[indice]);

                // Se não existe transição, vai para estado morto
                if (proximoEstado == null)
                {
                    // Completa o log da linha anterior
                    log.Items[log.Items.Count - 1] += "q2 (estado morto)";
                    log.Items.Add("NÃO VAI PARA NENHUM ESTADO VÁLIDO");
                    return false;
                }

                // Completa o log mostrando o destino
                log.Items[log.Items.Count - 1] += proximoEstado;

                estadoAtual = proximoEstado;
            }

            // Verifica se terminou em estado final
            if (TabelaDeTransicao[estadoAtual].EhEstadoFinal())
            {
                log.Items.Add("ESTADO FINAL");
                return true;
            }
            else
            {
                log.Items.Add("NÃO É ESTADO FINAL");
                return false;
            }
        }
    }
}

