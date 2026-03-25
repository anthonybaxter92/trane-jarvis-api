namespace JARVIS.Shared.DTOs;

public class PatchPanelResponseDTO
{
	public string PatchPanelName { get; set; } = string.Empty;
	public string PlantName { get; set; } = string.Empty;
	public string IdfName { get; set; } = string.Empty;
    //public string NodeName { get; set; } = string.Empty;

    public List<PatchPanelNodesDTO> NodesDetails { get; set; } = new List<PatchPanelNodesDTO>();

}

public class PatchPanelNodesDTO
{
    public List<NodeDTO> AvailableNodes { get; set; }

    public List<NodeDTO> UsedNodes { get; set; }
    public List<NodeDTO> DamagedNodes { get; set; }
}
public class NodeDTO
{
    public string NodeName { get; set; }

}
