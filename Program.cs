double saldo = 1000.0;
int opcao = 0;

do
{   
    Console.WriteLine("Bem-vindo ao sistema digital financeiro");
    Console.WriteLine(" 1 - Ver Saldo \n 2 - Depositar \n 3 - Sacar \n 4 - Sair");

    Console.WriteLine("Escolha uma das opções: ");
    opcao = Convert.ToInt16(Console.ReadLine());

    switch (opcao)
    {
        case 1:
            Console.WriteLine($"Seu Saldo Atual é: R$ {saldo}");
            break;

        case 2:
            Console.WriteLine("Informe o valor a ser depositado: ");
            double deposito = Convert.ToDouble(Console.ReadLine());
            saldo += deposito;

            Console.WriteLine($"O deposito de R$ {deposito} foi efetuado com sucesso!");
            break;

        case 3:
            Console.WriteLine("Informe o valor a ser sacado: ");
            double saque = Convert.ToDouble(Console.ReadLine());

            if (saldo <= 0)
            {
                Console.WriteLine("Saldo Inválido");
            } else
            {
                saldo -= saque;
                Console.WriteLine($"O saque de R$ {saque} foi efetuado com sucesso!");
            }
            break;

        case 4: 
            Console.WriteLine("Sistema encerrado");
            break;
        default:
            Console.WriteLine("Opção invalida, por favor digite a opção correta.");
            break;

    }

} while (opcao != 4);