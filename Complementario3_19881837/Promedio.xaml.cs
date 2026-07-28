namespace Complementario3_19881837;

public partial class Promedio : ContentPage
{
	public Promedio()
	{
		InitializeComponent();
	}

    private void Button_Clicked(object sender, EventArgs e)
    {
		double nota1, nota2, nota3, nota4, nota5, promedio;
		nota1 = Convert.ToDouble(Entry1.Text);
        nota2 = Convert.ToDouble(Entry2.Text);
        nota3 = Convert.ToDouble(Entry3.Text);
        nota4 = Convert.ToDouble(Entry4.Text);
        nota5 = Convert.ToDouble(Entry5.Text);
        promedio = (nota1 + nota2 + nota3 + nota4 + nota5) / 5;
        Entryp.Text = promedio.ToString();
    }
}