using VeterinariaApi.Entidades;

namespace VeterinariaApi.Logica;
public interface IAtencionService
{
    Task<IEnumerable<Atencion>> ObtenerTodos();
    Task<Atencion?> ObtenerPorId(int id);
    Task<Atencion> Crear(Atencion a);
    Task<bool> Eliminar(int id);
    Task<IEnumerable<Atencion>> BuscarPorNombre(string nombre);
    Task<IEnumerable<Atencion>> ObtenerAtencionesPorDiagnostico(string diagnostico);
    Task<Atencion?> Actualizar(int id, Atencion a);
    Task<IEnumerable<Atencion>> BuscarPorDiagnostico(string diagnostico);
    Task<IEnumerable<Atencion>> ObtenerAtencionesPorAnimal(int idAnimal);
    Task<IEnumerable<Atencion>> ObtenerAtencionesPorMedicamento(int idMedicamento);
    Task<IEnumerable<Animal>> ObtenerAnimalesPorAtencion(int idAtencion);
    Task<IEnumerable<Medicamento>> ObtenerMedicamentosPorAtencion(int idAtencion);
    Task<IEnumerable<Dueno>> ObtenerDuenosPorAtencion(int idAtencion);
    Task<IEnumerable<TipoAnimal>> ObtenerTipoAnimalesPorAtencion(int idAtencion);
    Task<IEnumerable<Atencion>> ObtenerAtencionesPorFecha(DateTime fecha);
    Task<IEnumerable<Atencion>> ObtenerAtencionesPorRangoFechas(DateTime fechaInicio, DateTime fechaFin);
    Task<IEnumerable<Atencion>> ObtenerAtencionesPorAnimalYFecha(int idAnimal, DateTime fecha);
    Task<IEnumerable<Atencion>> ObtenerAtencionesPorMedicamentoYFecha(int idMedicamento, DateTime fecha);
    Task<IEnumerable<Atencion>> ObtenerAtencionesPorDiagnosticoYFecha(string diagnostico, DateTime fecha);
    Task<IEnumerable<Atencion>> ObtenerAtencionesPorAnimalMedicamentoYFecha(int idAnimal, int idMedicamento, DateTime fecha);
    Task<IEnumerable<Atencion>> ObtenerAtencionesPorAnimalDiagnosticoYFecha(int idAnimal, string diagnostico, DateTime fecha);
    Task<IEnumerable<Atencion>> ObtenerAtencionesPorMedicamentoDiagnosticoYFecha(int idMedicamento, string diagnostico, DateTime fecha);
    Task<IEnumerable<Atencion>> ObtenerAtencionesPorAnimalMedicamentoDiagnosticoYFecha(int idAnimal, int idMedicamento, string diagnostico, DateTime fecha);
    Task<IEnumerable<Atencion>> ObtenerAtencionesPorRangoFechasYDiagnostico(DateTime fechaInicio, DateTime fechaFin, string diagnostico);
    Task<IEnumerable<Atencion>> ObtenerAtencionesPorRangoFechasYAnimal(DateTime fechaInicio, DateTime fechaFin, int idAnimal);
    Task<IEnumerable<Atencion>> ObtenerAtencionesPorRangoFechasYMedicamento(DateTime fechaInicio, DateTime fechaFin, int idMedicamento);
    Task<IEnumerable<Atencion>> ObtenerAtencionesPorRangoFechasYAnimalYMedicamento(DateTime fechaInicio, DateTime fechaFin, int idAnimal, int idMedicamento);
    Task<IEnumerable<Atencion>> ObtenerAtencionesPorRangoFechasYAnimalYDiagnostico(DateTime fechaInicio, DateTime fechaFin, int idAnimal, string diagnostico);
    Task<IEnumerable<Atencion>> ObtenerAtencionesPorRangoFechasYMedicamentoYDiagnostico(DateTime fechaInicio, DateTime fechaFin, int idMedicamento, string diagnostico);
    Task<IEnumerable<Atencion>> ObtenerAtencionesPorRangoFechasYAnimalYMedicamentoYDiagnostico(DateTime fechaInicio, DateTime fechaFin, int idAnimal, int idMedicamento, string diagnostico);
    Task<IEnumerable<Atencion>> ObtenerAtencionesPorRangoFechasYAnimalYMedicamentoYDiagnosticoYFecha(DateTime fechaInicio, DateTime fechaFin, int idAnimal, int idMedicamento, string diagnostico, DateTime fecha);
}