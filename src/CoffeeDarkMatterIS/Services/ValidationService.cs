namespace CoffeeDarkMatterIS.Services;

public static class ValidationService
{
    public static bool Required(TextBox textBox, string fieldName, ErrorProvider errorProvider)
    {
        if (!string.IsNullOrWhiteSpace(textBox.Text))
        {
            errorProvider.SetError(textBox, string.Empty);
            return true;
        }

        errorProvider.SetError(textBox, $"Поле «{fieldName}» обязательно для заполнения.");
        return false;
    }
}
