using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prova001
{
    internal class Estado
    {
            private bool EstadoFinal;

            // Tabela de transição de estados: chave = símbolo lido, valor = próximo estado (nome)
            Dictionary<char, string> Transicoes;

            // Construtor
            public Estado(bool tipoEstado)
            {
                this.EstadoFinal = tipoEstado;
                Transicoes = new Dictionary<char, string>();
            }

            // Adiciona uma transição: dado um símbolo, vai para o estado destino
            public void AdicionarTransicao(char simbolo, string estadoDestino)
            {
                Transicoes.Add(simbolo, estadoDestino);
            }

            // Retorna se é um estado final ou não
            public bool EhEstadoFinal()
            {
                return EstadoFinal;
            }

            
            // Retorna null se não houver transição para aquele símbolo
            public string ObterProximoEstado(char simboloLido)
            {
                if (Transicoes.ContainsKey(simboloLido))
                    return Transicoes[simboloLido];
                else
                    return null;
            }
        }
    }

