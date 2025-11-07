namespace ProjetoTeste;

public class UnitTest1
{
     public static int Add(int x, int y) =>
        x + y;

    [Fact]
    public void Bom() =>
        Assert.Equal(4, Add(2, 2));

    [Fact]
    public void Ruim() =>
        Assert.Equal(5, Add(2, 2));
}
