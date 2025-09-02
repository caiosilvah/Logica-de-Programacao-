//Variaveis
//c# - Linguagem FORTEMENTE tipada
//tipos de dados: string, int, float, double, boll
//tipoDeDado nomeDaVariavel = 

string nome = "Laura"; //Criando e atribuindo a variavel
int idade = 18; //Criei e atribui a variavel
Console.WriteLine("O nome do usuario e: " + nome); //Imprime a variavel no caso o nome com 
//!Com o @ e possivel quebrar as linhas 
Console.WriteLine(@$" A idade do usuario e: {idade}"); //Imprime a variavel no caso o idade com a interpolação

// var 
var nomeDois = "Caio";
var idadeDois = 17;
var verificacao = true;
Console.WriteLine(nomeDois);
Console.WriteLine(idadeDois);
Console.WriteLine(verificacao);

//constates -> valores fixos
const int qtdDeMeses = 12;
Console.WriteLine(qtdDeMeses);

//Operadores aritmeticos:
//+
//-
//* -> multiplicacao
// /
// % -> resto/mod

Console.WriteLine("------------OPERADORES ARITMETICOS--------------");
int anoAtual = 2025;
int anoNascimentos = 2008;

int idade3 = anoAtual - anoNascimentos;

Console.WriteLine("A idade de Dani e: " + idade3);

float trocadoMae = 2.20f;
float trocadoVo = 150.60f;

float trocadoTotal = trocadoMae + trocadoVo;
Console.WriteLine("O trocado foi de: R$" + trocadoTotal);


int numero01 = 6;
int numero02 = 2;

int multiplicacao = numero01 * numero02;
int divisao = numero01 / numero02;
int resto = numero01 % numero02;

Console.WriteLine($"O resultado da multiplicacao e: {multiplicacao}");
Console.WriteLine($"O resultado da divisao e: {divisao}");
Console.WriteLine($"O resultado do resto e: {resto}");


Console.WriteLine("------------OPERADORES LOGICOS--------------");
// && -> (e) ambas consicoes verdadeiras = ele entra no if
// || -> (ou) se uma das condicoes for verdadeira = ele entra no if
// !  -> não
int idadeDaBelly = 18;
bool suco = false;
bool roupaDeTime = true;

if(idadeDaBelly >= 18 && !suco || !roupaDeTime)
{
    Console.WriteLine("VAMOS COMECAR, TUTS TUTS TUTS");
}
else
{
    Console.WriteLine("Uma pena, e proibido a entrada de menores de idade!");
}


Console.WriteLine("------------OPERADORES CONDICIONAIS--------------");
// == igual
// != diferente
// <  menor
// >  maior
// <= menor igual
// >= maior igual

int dindinDoRyan = 100;
int dindinDoSillas = 100;

if(dindinDoRyan > dindinDoSillas )
{
    Console.WriteLine("O Ryan paga a pizza hoje");
} else if (dindinDoSillas < dindinDoRyan) {
    Console.WriteLine("O Sillas paga a pizza hoje");
}else{
     Console.WriteLine("Vao ter que rachar a contaa!");
}



Console.WriteLine("------------------------------------------");

//switch case
    string diaDaSemana = "Terça-Feira";

    switch (diaDaSemana.ToLower())
    {
        case "domingo":
              Console.WriteLine("Domingou, hora do fantastico");
              break;
        case "segunda":
              Console.WriteLine("tem clube na escola😁");
              break;
        case "terca":
              Console.WriteLine("tem senai 💕");
              break;
        case "quarta":
              Console.WriteLine("Eletiva e clube na escola");
              break;
        case "quinta":
              Console.WriteLine("acabandoooo o senai");
              break;
        case "sexta":
              Console.WriteLine("sextou 😈");
              break;
        case "sabado":
              Console.WriteLine("dia de curso de barbeiro");
              break;
            default:
                Console.WriteLine($"ops esse dia no exist");
                break;
    }
    

//Lacos
Console.WriteLine("------------LACOS DE REPETICAO--------------");
//for (inicializador; condicao; incrementar/decrementar)
for(int i = 0; i <= 10; i++)
{
    Console.WriteLine(i);
}
//i-- == i - 1
//i++ == i + 1
for(int i = 10; i >= 10; i--)
{
    Console.WriteLine(i);
}

//while(condicao){}
bool amarVoce = true;

while (amarVoce)
{
    Console.WriteLine($"TE AMO❤️❤️");
    amarVoce = false;
}
//do while
bool minerio = false;

do{
    Console.WriteLine("Minerando para xuxu💎⛏️⚒️");
}while (minerio);


Console.WriteLine("------------------------------------------");


//do while
//

Console.WriteLine("------------------------------------------");