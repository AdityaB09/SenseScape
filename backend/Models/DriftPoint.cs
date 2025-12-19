namespace SenseScape.Api.Models;

public class DriftPoint
{
    public string Bucket { get; set; } = "";
    public int ClusterId { get; set; }
    public double Tension { get; set; }
    public double Spread { get; set; }
    public int Volume { get; set; }
}
