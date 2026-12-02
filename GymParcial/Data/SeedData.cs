using System;
using System.Collections.Generic;
using System.Linq;
using GymParcial.Models;

namespace GymParcial.Data
{
    public static class SeedData
    {
        public static void Initialize(GymDbContext context)
        {
            context.Database.EnsureCreated();

            if (context.Clientes.Any())
            {
                return; // La base de datos ya tiene información
            }

            var hoy = DateTime.Today;

            // ---------- Membresías ----------
            var membresias = new List<Membresia>
            {
                new Membresia { Nombre = "Día", Descripcion = "Pase de un solo día", DuracionDias = 1, Precio = 8m, Activa = true },
                new Membresia { Nombre = "Mensual", Descripcion = "Acceso completo por 30 días", DuracionDias = 30, Precio = 50m, Activa = true },
                new Membresia { Nombre = "Trimestral", Descripcion = "Acceso completo por 90 días", DuracionDias = 90, Precio = 130m, Activa = true },
                new Membresia { Nombre = "Semestral", Descripcion = "Acceso completo por 180 días", DuracionDias = 180, Precio = 230m, Activa = true },
                new Membresia { Nombre = "Anual", Descripcion = "Acceso completo por 365 días", DuracionDias = 365, Precio = 400m, Activa = true },
            };
            context.Membresias.AddRange(membresias);
            context.SaveChanges();

            // ---------- Entrenadores ----------
            var entrenadores = new List<Entrenador>
            {
                new Entrenador { Nombre = "Joel", Apellido = "Ramírez", Especialidad = "Musculación", Telefono = "3001112233", Email = "joel.ramirez@joefitness.com", Activo = true },
                new Entrenador { Nombre = "Marcela", Apellido = "Suárez", Especialidad = "Crossfit", Telefono = "3002223344", Email = "marcela.suarez@joefitness.com", Activo = true },
                new Entrenador { Nombre = "Esteban", Apellido = "Londoño", Especialidad = "Boxeo", Telefono = "3003334455", Email = "esteban.londono@joefitness.com", Activo = true },
                new Entrenador { Nombre = "Paola", Apellido = "Jiménez", Especialidad = "Yoga y movilidad", Telefono = "3004445566", Email = "paola.jimenez@joefitness.com", Activo = true },
                new Entrenador { Nombre = "Ricardo", Apellido = "Peña", Especialidad = "Entrenamiento funcional", Telefono = "3005556677", Email = "ricardo.pena@joefitness.com", Activo = true },
            };
            context.Entrenadores.AddRange(entrenadores);
            context.SaveChanges();

            // ---------- Rutinas ----------
            var rutinas = new List<Rutina>
            {
                new Rutina { Nombre = "Fuerza - Tren superior", Descripcion = "Rutina enfocada en pecho, espalda y brazos", NivelDificultad = "Intermedio", EntrenadorId = entrenadores[0].Id },
                new Rutina { Nombre = "Fuerza - Tren inferior", Descripcion = "Rutina enfocada en piernas y glúteos", NivelDificultad = "Intermedio", EntrenadorId = entrenadores[0].Id },
                new Rutina { Nombre = "Crossfit WOD", Descripcion = "Entrenamiento funcional de alta intensidad", NivelDificultad = "Avanzado", EntrenadorId = entrenadores[1].Id },
                new Rutina { Nombre = "Boxeo - Fundamentos", Descripcion = "Técnica, golpeo y acondicionamiento", NivelDificultad = "Principiante", EntrenadorId = entrenadores[2].Id },
                new Rutina { Nombre = "Boxeo - Avanzado", Descripcion = "Combinaciones y sparring controlado", NivelDificultad = "Avanzado", EntrenadorId = entrenadores[2].Id },
                new Rutina { Nombre = "Yoga restaurativo", Descripcion = "Movilidad, respiración y recuperación", NivelDificultad = "Principiante", EntrenadorId = entrenadores[3].Id },
                new Rutina { Nombre = "Funcional Full Body", Descripcion = "Rutina de cuerpo completo con peso corporal", NivelDificultad = "Intermedio", EntrenadorId = entrenadores[4].Id },
                new Rutina { Nombre = "Pérdida de peso", Descripcion = "Cardio + fuerza combinados", NivelDificultad = "Principiante", EntrenadorId = entrenadores[4].Id },
            };
            context.Rutinas.AddRange(rutinas);
            context.SaveChanges();

            // ---------- Clientes ----------
            string[] nombres = { "Carlos", "María", "Luis", "Ana", "Jorge", "Laura", "Pedro", "Sofía", "Diego", "Valentina", "Andrés", "Camila", "Miguel", "Daniela", "Santiago" };
            string[] apellidos = { "Gómez", "Rodríguez", "Pérez", "López", "Martínez", "García", "Hernández", "Torres", "Ramírez", "Flores", "Castro", "Morales", "Ortiz", "Silva", "Vargas" };
            string[] metodosPago = { "Efectivo", "Tarjeta", "Transferencia" };

            var clientes = new List<Cliente>();
            for (int i = 0; i < nombres.Length; i++)
            {
                var fechaRegistro = hoy.AddMonths(-(i % 12)).AddDays(-((i % 5) * 3));
                clientes.Add(new Cliente
                {
                    Nombre = nombres[i],
                    Apellido = apellidos[i],
                    Documento = $"1{i:D8}",
                    Email = Normalizar($"{nombres[i]}.{apellidos[i]}@correo.com".ToLower()),
                    Telefono = $"300{i:D7}",
                    FechaNacimiento = new DateTime(1985 + (i % 20), ((i % 12) + 1), ((i % 27) + 1)),
                    Direccion = $"Calle {i + 10} # {i + 1}-{i + 20}",
                    FechaRegistro = fechaRegistro,
                    Activo = i % 3 != 2,
                });
            }
            context.Clientes.AddRange(clientes);
            context.SaveChanges();

            // ---------- Inscripciones y Pagos ----------
            var inscripciones = new List<Inscripcion>();
            var pagos = new List<Pago>();

            for (int i = 0; i < clientes.Count; i++)
            {
                var cliente = clientes[i];
                var membresiaBase = membresias[i % membresias.Count];

                var primeraInicio = cliente.FechaRegistro;
                var primeraFin = primeraInicio.AddDays(membresiaBase.DuracionDias);

                var primera = new Inscripcion
                {
                    ClienteId = cliente.Id,
                    MembresiaId = membresiaBase.Id,
                    FechaInicio = primeraInicio,
                    FechaFin = primeraFin,
                    Precio = membresiaBase.Precio,
                    EsRenovacion = false,
                    FechaRegistro = primeraInicio,
                };
                inscripciones.Add(primera);

                // Dos terceras partes de los clientes tienen una membresía vigente (renovación)
                if (i % 3 != 2)
                {
                    var membresiaRenovacion = membresias[(i + 1) % membresias.Count];
                    var renovacionInicio = primeraFin < hoy ? primeraFin : hoy.AddDays(-(i % 10));
                    var renovacionFin = renovacionInicio.AddDays(membresiaRenovacion.DuracionDias);

                    var renovacion = new Inscripcion
                    {
                        ClienteId = cliente.Id,
                        MembresiaId = membresiaRenovacion.Id,
                        FechaInicio = renovacionInicio,
                        FechaFin = renovacionFin,
                        Precio = membresiaRenovacion.Precio,
                        EsRenovacion = true,
                        FechaRegistro = renovacionInicio,
                    };
                    inscripciones.Add(renovacion);
                }
            }
            context.Inscripciones.AddRange(inscripciones);
            context.SaveChanges();

            foreach (var inscripcion in inscripciones)
            {
                pagos.Add(new Pago
                {
                    ClienteId = inscripcion.ClienteId,
                    InscripcionId = inscripcion.Id,
                    Fecha = inscripcion.FechaInicio,
                    Monto = inscripcion.Precio,
                    MetodoPago = metodosPago[inscripcion.Id % metodosPago.Length],
                    Concepto = inscripcion.EsRenovacion ? "Renovación de membresía" : "Inscripción de membresía",
                });
            }
            context.Pagos.AddRange(pagos);
            context.SaveChanges();

            // ---------- Rutinas asignadas ----------
            var clienteRutinas = new List<ClienteRutina>();
            for (int i = 0; i < clientes.Count; i++)
            {
                if (i % 2 == 0)
                {
                    clienteRutinas.Add(new ClienteRutina
                    {
                        ClienteId = clientes[i].Id,
                        RutinaId = rutinas[i % rutinas.Count].Id,
                        FechaAsignacion = clientes[i].FechaRegistro.AddDays(3),
                    });
                }
                if (i % 5 == 0)
                {
                    clienteRutinas.Add(new ClienteRutina
                    {
                        ClienteId = clientes[i].Id,
                        RutinaId = rutinas[(i + 3) % rutinas.Count].Id,
                        FechaAsignacion = hoy.AddDays(-(i % 7)),
                    });
                }
            }
            context.ClienteRutinas.AddRange(clienteRutinas);
            context.SaveChanges();

            // ---------- Asistencias ----------
            int[] horasPico = { 6, 7, 8, 12, 17, 18, 19, 20 };
            var asistencias = new List<Asistencia>();
            for (int i = 0; i < clientes.Count; i++)
            {
                if (!clientes[i].Activo) continue;

                int[] diasAtras = { 1, 2, 3, 5, 7, 9, 11, 13 };
                foreach (var dia in diasAtras)
                {
                    if ((i + dia) % 3 == 0) continue; // no todos asisten todos los días

                    var hora = horasPico[(i + dia) % horasPico.Length];
                    asistencias.Add(new Asistencia
                    {
                        ClienteId = clientes[i].Id,
                        Fecha = hoy.AddDays(-dia),
                        HoraEntrada = new TimeSpan(hora, (i * 7) % 60, 0),
                        HoraSalida = new TimeSpan(hora + 1, (i * 11) % 60, 0),
                    });
                }
            }
            context.Asistencias.AddRange(asistencias);
            context.SaveChanges();

            // ---------- Equipos ----------
            var equipos = new List<Equipo>
            {
                new Equipo { Nombre = "Cinta de correr #1", Categoria = "Cardio", Estado = "Disponible", FechaAdquisicion = hoy.AddYears(-2) },
                new Equipo { Nombre = "Cinta de correr #2", Categoria = "Cardio", Estado = "Disponible", FechaAdquisicion = hoy.AddYears(-2) },
                new Equipo { Nombre = "Bicicleta estática #1", Categoria = "Cardio", Estado = "Disponible", FechaAdquisicion = hoy.AddYears(-1) },
                new Equipo { Nombre = "Elíptica #1", Categoria = "Cardio", Estado = "Mantenimiento", FechaAdquisicion = hoy.AddYears(-3) },
                new Equipo { Nombre = "Press de banca", Categoria = "Fuerza", Estado = "Disponible", FechaAdquisicion = hoy.AddYears(-2) },
                new Equipo { Nombre = "Multifuerza", Categoria = "Fuerza", Estado = "Disponible", FechaAdquisicion = hoy.AddYears(-1) },
                new Equipo { Nombre = "Rack de sentadillas", Categoria = "Fuerza", Estado = "Disponible", FechaAdquisicion = hoy.AddYears(-1) },
                new Equipo { Nombre = "Set de mancuernas", Categoria = "Fuerza", Estado = "Disponible", FechaAdquisicion = hoy.AddYears(-2) },
                new Equipo { Nombre = "Zona funcional / TRX", Categoria = "Funcional", Estado = "Disponible", FechaAdquisicion = hoy.AddMonths(-8) },
                new Equipo { Nombre = "Sacos de boxeo", Categoria = "Funcional", Estado = "Disponible", FechaAdquisicion = hoy.AddMonths(-6) },
            };
            context.Equipos.AddRange(equipos);
            context.SaveChanges();

            var usosEquipo = new List<UsoEquipo>();
            for (int e = 0; e < equipos.Count; e++)
            {
                int usosPorEquipo = 3 + (e % 4);
                for (int u = 0; u < usosPorEquipo; u++)
                {
                    var cliente = clientes[(e + u) % clientes.Count];
                    usosEquipo.Add(new UsoEquipo
                    {
                        EquipoId = equipos[e].Id,
                        ClienteId = cliente.Id,
                        Fecha = hoy.AddDays(-((e + u) % 10)),
                        DuracionMinutos = 15 + ((e * 7 + u * 5) % 45),
                    });
                }
            }
            context.UsosEquipo.AddRange(usosEquipo);
            context.SaveChanges();
        }

        private static string Normalizar(string texto)
        {
            return texto
                .Replace("á", "a").Replace("é", "e").Replace("í", "i")
                .Replace("ó", "o").Replace("ú", "u").Replace("ñ", "n");
        }
    }
}
