using System;
using System.Collections.Generic;

public abstract class DocumentoFiscal
{
    public string Numero { get; set; }

    public DocumentoFiscal(string numero)
    {
        Numero = numero;
    }

    public abstract void GenerarPDF();
}

public class Factura : DocumentoFiscal
{
    public Factura(string numero) : base(numero) { }

    public override void GenerarPDF()
    {
        Console.WriteLine($"Generando PDF de Factura Nº {Numero}");
    }
}

public class NotaCredito : DocumentoFiscal
{
    public NotaCredito(string numero) : base(numero) { }

    public override void GenerarPDF()
    {
        Console.WriteLine($"Generando PDF de Nota de Crédito Nº {Numero}");
    }
}

public class NotaDebito : DocumentoFiscal
{
    public NotaDebito(string numero) : base(numero) { }

    public override void GenerarPDF()
    {
        Console.WriteLine($"Generando PDF de Nota de Débito Nº {Numero}");
    }
}

public class GestorDocumentos
{
    private readonly List<DocumentoFiscal> documentos = new();

    public void AgregarDocumento(DocumentoFiscal documento)
    {
        documentos.Add(documento);
    }

    public void GenerarTodosPDF()
    {
        Console.WriteLine("== Generación de PDFs de documentos fiscales ==");
        foreach (var doc in documentos)
        {
            doc.GenerarPDF(); // Polimorfismo en acción
        }
    }
}

class Program
{
    static void Main()
    {
        GestorDocumentos gestor = new GestorDocumentos();

        gestor.AgregarDocumento(new Factura("F-00123"));
        gestor.AgregarDocumento(new NotaCredito("NC-00456"));
        gestor.AgregarDocumento(new NotaDebito("ND-00789"));

        gestor.GenerarTodosPDF();

        Console.WriteLine("\nPresione una tecla para salir...");
        Console.ReadKey();
    }
}
