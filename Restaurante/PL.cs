using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurante
{
    public class PL
    {


        static void Main(string[] args)
        {
            Console.WriteLine("Buen día, sistema de restaurante");
            Console.WriteLine("1) Agregar restaurante");
            Console.WriteLine("2) Eliminar restaurante");
            Console.WriteLine("3) Consultar la Base de Datos");
            Console.WriteLine("4) Actualizar restaurante por ID");
            Console.WriteLine("5) Consultar restaurante por ID");
            Console.WriteLine("6) Salir");

            string opcion = Console.ReadLine();

            //Add
          /*  if (opcion == "1")
            {
                ML.RestauranteML restauranteML = new ML.RestauranteML();

                Console.WriteLine("Dime el nombre del restaurante:");
                restauranteML.Nombre = Console.ReadLine();
                Console.WriteLine("Dime el slogan del restaurante");
                restauranteML.Slogan = Console.ReadLine();
                Console.WriteLine("Dime la capacida del restaurante");
                restauranteML.Capacidad = Console.ReadLine();
                Console.WriteLine("Dame la fecha de apertura");
                restauranteML.FechaApertura = Console.ReadLine();



                bool resultado = BL.RestauranteBL.Add(restauranteML);
            }
                if (resultado)
            {
                Console.WriteLine("Usuario agregado correctamente.");
            }
            else
            {
                Console.WriteLine("Error al agregar el usuario.");
            }
        
            */




             if (opcion == "2")
            {
                Console.WriteLine("Dame el ID que quieres borrar:");
                int idRestaurante = int.Parse(Console.ReadLine());

                ML.Result result = BL.RestauranteBL.Delete(idRestaurante);

                if (result.Correct)
                {
                    Console.WriteLine(" Sí se borró");
                }
                else
                {
                    Console.WriteLine(" No se pudo borrar");
                    Console.WriteLine(result.ErrorMessage);
                }

            }

            else if (opcion == "3") // consultar BD
            {
                ML.Result result = BL.RestauranteBL.GetAll();

                if (result.Correct)
                {
                    foreach (ML.RestauranteML restaurante in result.Objects)
                    {
                        Console.WriteLine("/////////////////////////////////////////////");
                        Console.WriteLine("ID: " + restaurante.IdRestaurante);
                        Console.WriteLine("Nombre: " + restaurante.Nombre);
                        Console.WriteLine("Slogan: " + restaurante.Slogan);
                        Console.WriteLine("Capacidad: " + restaurante.Capacidad);
                        Console.WriteLine("Fecha de apertura: " + restaurante.FechaApertura.ToShortDateString());
                        Console.WriteLine("/////////////////////////////////////////////");
                        Console.WriteLine();
                    }
                }
                else
                {
                    Console.WriteLine("Error al consultar restaurantes");
                    Console.WriteLine(result.ErrorMessage);
                }
            }

            else if (opcion == "5")
            {
                Console.WriteLine("Dime que ID quieres consultar");
                int IdUsuario = int.Parse(Console.ReadLine());

                ML.Result result = BL.RestauranteBL.GetAll();
                if (result != null)
                {
                    foreach (ML.RestauranteML restaurante in result.Objects)
                    {
                        Console.WriteLine("/////////////////////////////////////////////");
                        Console.WriteLine("ID: " + restaurante.IdRestaurante);
                        Console.WriteLine("Nombre: " + restaurante.Nombre);
                        Console.WriteLine("Slogan: " + restaurante.Slogan);
                        Console.WriteLine("Capacidad: " + restaurante.Capacidad);
                        Console.WriteLine("Fecha de apertura: " + restaurante.FechaApertura.ToShortDateString());
                        Console.WriteLine("/////////////////////////////////////////////");
                        Console.WriteLine();
                    }
                }
                else
                {
                    Console.WriteLine("No se encontro ese ID.");


                }

            }



        }
    }
}






















/*
        Console.WriteLine("Que ocupas");
   

        string opcion = Console.ReadLine();

        //////////////////////////////////////////////////////

        if (opcion == "1")
        {
            ML.Usuarios usuarios = new ML.Usuarios();
            usuarios.Rol = new ML.Rol();

            Console.WriteLine("Dime tu nombre:");
            usuarios.Nombre = Console.ReadLine();

            Console.WriteLine("Dime tu musica favorita:");
            usuarios.MUSICA = Console.ReadLine();

            Console.WriteLine("Dime cuantos años tienes:");

            usuarios.AÑOS = byte.Parse(Console.ReadLine());

            Console.WriteLine("Dame tu fecha de nacimiento (1999-09-09):");
            usuarios.FechaNacimiento = DateTime.Parse(Console.ReadLine());

            Console.WriteLine("Dame tu UserName");
            usuarios.UserName = Console.ReadLine();

            Console.WriteLine("Dame tu apellido paterno");
            usuarios.ApellidoPaterno = Console.ReadLine();

            Console.WriteLine("Dame tu apellido materno");
            usuarios.ApellidoMaterno = Console.ReadLine();

            Console.WriteLine("Dame tu Email");
            usuarios.Email = Console.ReadLine();

            Console.WriteLine("Dame tu contrasena");
            usuarios.Password = Console.ReadLine();

            Console.WriteLine("Dime tu sexo M o H");
            usuarios.Sexo = Console.ReadLine();

            Console.WriteLine("Dime tu celular ");
            usuarios.Celular = Console.ReadLine();  

            Console.WriteLine("Dime tu telefono");
            usuarios.Telefono = Console.ReadLine();

            Console.WriteLine("Dime tun estatus True or False");
            usuarios.Estatus = bool.Parse(Console.ReadLine());

            Console.WriteLine("Dime tu CURP");
            usuarios.CURP = Console.ReadLine();

            Console.WriteLine("Dime tu IDRol");
            usuarios.Rol.IdRol = int.Parse(Console.ReadLine());




            bool resultado = BL.Usuarios.Add(usuarios);
            if (resultado)
            {
                Console.WriteLine("Usuario agregado correctamente.");
            }
            else
            {
                Console.WriteLine("Error al agregar el usuario.");
            }
        }


        //////////////////////////////////////

        else if (opcion == "2")
        {
            Console.WriteLine("Dame el ID que quieres borrar:");
            int IdUsuario = int.Parse(Console.ReadLine());

            bool respuesta = BL.Usuarios.Delete(IdUsuario);
            if (respuesta)
            {
                Console.WriteLine("Si se borró");
            }
            else
            {
                Console.WriteLine("No pues no se borró");
            }
        }

        ///////////////////////////////////////////

        else if (opcion == "3")
        {
            //List<object> registros = BL.Usuarios.GetAll();

            //foreach (ML.Usuarios usuarios in registros)
            //{

            //    Console.WriteLine("///////////////////////////////////////////////////////////////////////");
            //    Console.WriteLine("El nombre del usuario es:"+ usuarios.Nombre);
            //    Console.WriteLine("El usuario tiene:" + usuarios.AÑOS + "  años ");
            //    Console.WriteLine("Al usuario le gusta la musica del tipo: " + usuarios.MUSICA);
            //    Console.WriteLine("Su fecha de nacimiento es:" + usuarios.FechaNacimiento.ToShortDateString());
            //    Console.WriteLine("El username es: " +  usuarios.UserName);
            //    Console.WriteLine("Su apellido paterno es :" + usuarios.ApellidoPaterno);
            //    Console.WriteLine("Su apellido materno es :" +  usuarios.ApellidoMaterno);
            //    Console.WriteLine("El email es:" +  usuarios.Email);
            //    Console.WriteLine("El password es:" + usuarios.Password);
            //    Console.WriteLine("Su sexo es:" + usuarios.Sexo);
            //    Console.WriteLine("Su telefono es:" +  usuarios.Telefono);
            //    Console.WriteLine("Su celular es: " + usuarios.Celular);
            //    Console.WriteLine("Su estatus es:" + usuarios.Estatus);
            //    Console.WriteLine("Su curp es:" +  usuarios.CURP);
            //  //  Console.WriteLine("Su Id de roll es de:" + ML.Rol.Rol.IdRol);
            //    Console.WriteLine("Su roll es de:" + usuarios.Rol.NombreRol);
            //    Console.WriteLine("");
            //    Console.WriteLine("///////////////////////////////////////////////////////////////////////");

            //}
        }

        ////////////////////////////////////////////////


      else if (opcion == "4")
      {
          {
              ML.Usuarios usuario = new ML.Usuarios();

              Console.WriteLine("Ingresa el ID del usuario que quieres actualizar:");
              usuario.IdUsuario = int.Parse(Console.ReadLine());

              Console.WriteLine("Ingresa el nuevo nombre:");
              usuario.Nombre = Console.ReadLine();

              Console.WriteLine("Ingresa el nuevo genero musical:");
              usuario.MUSICA = Console.ReadLine();

             Console.WriteLine("Ïngresa tu edad por favor" ); 
              usuario.AÑOS = byte.Parse(Console.ReadLine());


              Console.WriteLine("Ingresa la nueva fecha de nacimiento (yyyy-MM-dd):");
              usuario.FechaNacimiento = DateTime.Parse(Console.ReadLine());

                Console.WriteLine("Dame tu UserName");
                usuario.UserName = Console.ReadLine();

                Console.WriteLine("Dame tu apellido paterno");
                usuario.ApellidoPaterno = Console.ReadLine();

                Console.WriteLine("Dame tu apellido materno");
                usuario.ApellidoMaterno = Console.ReadLine();

                Console.WriteLine("Dame tu Email");
                usuario.Email = Console.ReadLine();

                Console.WriteLine("Dame tu contrasena");
                usuario.Password = Console.ReadLine();

                Console.WriteLine("Dime tu sexo M o H");
                usuario.Sexo = Console.ReadLine();

                Console.WriteLine("Dime tu celular ");
                usuario.Celular = Console.ReadLine();

                Console.WriteLine("Dime tu telefono");
                usuario.Telefono = Console.ReadLine();

                Console.WriteLine("Dime tun estatus True or False");
                usuario.Estatus = bool.Parse(Console.ReadLine());

                Console.WriteLine("Dime tu CURP");
                usuario.CURP = Console.ReadLine();

                Console.WriteLine("Dime tu IdRol");
                usuario.Rol.IdRol = int.Parse(Console.ReadLine());

                bool resultado = BL.Usuarios.Update(usuario);

              if (resultado)
              {
                  Console.WriteLine("Usuario actualizado correctamente.");
              }
              else
              {
                  Console.WriteLine("No se pudo actualizar el usuario.");
              }
          }


       }


      /////////////////////////////////////////////

      else if (opcion == "5")
      {
        //  Console.WriteLine("Dime que ID quieres consultar");
        //  int IdUsuario = int.Parse(Console.ReadLine());

        //  ML.Usuarios usuario = BL.Usuarios.GetByID(IdUsuario);
        //  if (usuario != null)
        //  {
        //        Console.WriteLine("El nombre del usuario es:" + usuario.Nombre);
        //        Console.WriteLine("Tiene "+ usuario.AÑOS  + " años " );
        //        Console.WriteLine("Su musica fav es: "+usuario.MUSICA);
        //        Console.WriteLine("Su fecha de nacimiento es:"+ usuario.FechaNacimiento.ToShortDateString());
        //        Console.WriteLine("Su username es :"+ usuario.UserName);
        //        Console.WriteLine("Su apellido paterno es:"+ usuario.ApellidoPaterno);
        //        Console.WriteLine("Su apellido materno es :"+ usuario.ApellidoMaterno);
        //        Console.WriteLine("su emai es :"+ usuario.Email);
        //        Console.WriteLine("Tu password es :"+ usuario.Password);
        //        Console.WriteLine("Tu sexo es :"+ usuario.Sexo);
        //        Console.WriteLine("Tu telefono es :" + usuario.Telefono);
        //        Console.WriteLine("Su celular es :" + usuario.Celular);
        //        Console.WriteLine("Tu estatus es: "+ usuario.Estatus);
        //        Console.WriteLine("Tu CURP es:" + usuario.CURP);
        //   //   Console.WriteLine("Tu Rol es el numero:" + usuario.Rol.IdRol);
        //        Console.WriteLine("Tu rol de trabajo es " + usuario.Rol.NombreRol);
        //    }
        //  else
        //  {
        //      Console.WriteLine("No se encontro ese ID.");


        //}

        }


        //////////////////////////////////////////

        else if (opcion == "6") {
          Console.WriteLine("Salir del programa");
          Environment.Exit(0);
      }
    }*/