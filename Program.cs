using DesafioPOO.Models;

// TODO: Realizar os testes com as classes Nokia e Iphone


Nokia nokia = new Nokia("19997650000", "C10", "12345678900", 8);
nokia.Ligar();
nokia.InstalarAplicativo("PDF");

Iphone iphone = new Iphone("19997750000", "S17", "12345678900", 16);
iphone.ReceberLigacao();
nokia.InstalarAplicativo("Excel");