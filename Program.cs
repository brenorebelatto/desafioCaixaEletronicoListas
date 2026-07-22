

float valorInput = 0;
float saldo = 0;
int option;
List<float> movimentacoes = new List<float>();

do
{
    Console.WriteLine("\n*Bem vindo ao CAIXA ELETRÔNICO 25h*");
    Console.WriteLine("- Selecione a opção desejada:");
    Console.WriteLine("(1) DEPOSITAR");
    Console.WriteLine("(2) SACAR");
    Console.WriteLine("(3) VERIFICAR EXTRATO");
    Console.WriteLine("(4) SAIR");
    option = int.Parse(Console.ReadLine());

    switch (option)
    {
        case 1:

            Console.WriteLine("\nDigite o valor a ser depositado:");
            valorInput = float.Parse(Console.ReadLine());
            saldo += valorInput;
            movimentacoes.Add(valorInput);

            break;

        case 2:
            Console.WriteLine("\nDigite o valor a ser sacado:");
            valorInput = float.Parse(Console.ReadLine());
            if (valorInput <= saldo)
            {
                saldo -= valorInput;
                movimentacoes.Add(-valorInput);
            }
            else
            {
                Console.WriteLine("\nSaldo Insuficiente, tente novamente com outro valor.");
            }
            break;

        case 3:
            Console.WriteLine("\n**EXTRATO BANCÁRIO**\n2");
            foreach (float valorHistorico in movimentacoes)
            {
                if (valorHistorico > 0)
                {
                    Console.WriteLine($"Depósito: R$ {valorHistorico:F2}");
                }
                else
                {
                    Console.WriteLine($"Saque: R$ {(valorHistorico):F2}");
                }
            }

            Console.WriteLine($"\nSaldo atual: [{saldo}]");

            break;

        case 4:

            break;
    }

} while (option != 4);