using System.Threading.Tasks;

namespace VehicleServiceTool.Tests
{
    public interface IServiceResetWorkflowTests
    {
        Task Demo_adapter_throws_on_reset_without_capability();
        void Vehicle_support_matrix_identifies_supported_vehicles();
    }
}