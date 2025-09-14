// Sobreescritura

A a = new A();
Console.WriteLine(a.Hello());

B b = new B();
Console.WriteLine(b.Hello());

public class A
{
    public virtual string Hello()
    {
        return "Hello from A";
    }
}

public class B : A
{
    public override string Hello()
    {
        return base.Hello() + ", Hello from B";
    }
}