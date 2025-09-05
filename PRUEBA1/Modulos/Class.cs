//plantilla, tablas de la base de datos
//para darle forma a la base
//modulos simeore mantienen las tablas(clases)


using System.ComponentModel.DataAnnotations;

namespace PRUEBA1.Modulos;

public class Person
{
    public Person() { }
    public Person(string name, string lastName) {
        Name = name;
        LastName = lastName;
    }
    [Key]
    public int Id { get; set; }

    [Required]
    public string Name { get; set; }

    [Required]
    public string LastName { get; set; }
    public DateTime Birthday { get; set; }
}
//una vez definida la table