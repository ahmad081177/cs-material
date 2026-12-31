using System;
public class Document
{
    private static int docCount = 0;
    public Document() { docCount++; }
    public static int GetDocCount() { return docCount; }
}
public class SignedDocument : Document
{
    private static int signedCount = 0;
    public SignedDocument() : base() { signedCount++; }
    public static int GetSignedCount() { return signedCount; }
}
public class P
{
    static void Main()
    {
        Document d1 = new Document();
        Document d2 = new Document();
        SignedDocument s1 = new SignedDocument();
        SignedDocument s2 = new SignedDocument();
        SignedDocument s3 = new SignedDocument();
        Console.WriteLine(Document.GetDocCount() + " " + SignedDocument.GetSignedCount());
        Document d3 = s1;
        Console.WriteLine(Document.GetDocCount() + " " + SignedDocument.GetSignedCount());
    }
}
