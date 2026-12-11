using System;
using System.Globalization;
using aleatory.Models;

{
    Aleatory n = new Aleatory();

    n.Numero = 55;
    n.Randon();
    n.Verificar(n.Numero, n.NumAleatory);

}
