using Syncfusion.Maui.Diagram;

namespace DiagramSample
{
    public partial class MainPage : ContentPage
    {
        

        public MainPage()
        {
            InitializeComponent();

            Node node1 = new Node
            {
                Id = "node1",
                OffsetX = 300,
                OffsetY = 60,
                Width = 120,
                Height = 40,
                
                Shape = new BasicShape()
                {
                    Shape = NodeBasicShapes.Ellipse
                }
            };
            
            ShapeStyle style = new ShapeStyle();
            style.Fill = Colors.CornflowerBlue;
            style.StrokeColor = Colors.Black;
            style.StrokeWidth = 2;
            style.StrokeDashArray = "0,0";
            node1.Style = style;

            node1.Annotations.Add(
                new ShapeAnnotation
                {
                    Id = "Begin",
                    Content = "Begin"
                });
            diagram.Nodes.Add(node1);

            Node node2 = new Node
            {
                Id = "node2",
                OffsetX = 300,
                OffsetY = 160,
                Width = 120,
                Height = 60,
                Shape = new FlowShape()
                {
                    Shape = NodeFlowShapes.PreDefinedProcess
                },
            };


            node2.Style = style;

            node2.Annotations.Add(
             new ShapeAnnotation
             {
                 Id = "Process",
                 Content = "Process",

             });

            diagram.Nodes.Add(node2);

            Node node3 = new Node
            {
                Id = "node3",
                OffsetX = 300,
                OffsetY = 245,
                Width = 40,
                Height = 40,
                Shape = new BasicShape()
                {
                    Shape = NodeBasicShapes.Ellipse
                },
            };

            node3.Style = style;

            node3.Annotations.Add(
             new ShapeAnnotation
             {
                 Id = "End",
                 Content = "End",

             });

            diagram.Nodes.Add(node3);

            Connector connector1 = new Connector
            {
                Id = "connector1",
                SourceID = "node1",
                TargetID = "node2"
            };
            diagram.Connectors.Add(connector1);

            Connector connector2 = new Connector
            {
                Id = "connector2",
                SourceID = "node2",
                TargetID = "node3",
            };
            diagram.Connectors.Add(connector2);
        }

        
    }
}
