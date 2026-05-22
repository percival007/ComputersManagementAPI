namespace ComputersManagementAPI.Models;

public class PCComponent
{
    public int PCId { get; set; }
    public PC PC { get; set; }

    public string ComponentCode { get; set; }
    public Component Component { get; set; }

    public int Amount { get; set; }
}