```mermaid
classDiagram
    class Form1 {
        -editor : MyEditor$
        -LoadToolIcons()
        -LoadEmbeddedImage(fileName) Image$
        +Form1_MouseDown(sender, e)
        +Form1_MouseMove(sender, e)
        +Form1_MouseUp(sender, e)
        #OnPaint(e)
        -ShapeTool_Click(sender, e)
        -Editor_TypeChanged(sender, e)
        -UpdateToolChecks()
        -objectToolStripMenuItem_DropDownOpening(sender, e)
    }
 
    class MyEditor {
        -shapes : Shape[120]
        -count : int
        -current : Shape?
        -drawing : bool
        -currentType : ShapeType
        -factories : Dictionary
        +TypeChanged : event
        +CurrentType : ShapeType
        +MouseDown(x, y)
        +MouseMove(x, y) bool
        +MouseUp(x, y)
        +Draw(g)
    }
 
    class ShapeType {
        <<enumeration>>
        Point
        Line
        Rectangle
        Ellipse
        NodeLine
        CubeCascade
    }
 
    class Shape {
        <<abstract>>
        +X1 : int
        +Y1 : int
        +X2 : int
        +Y2 : int
        +Draw(g, rubber)*
    }
 
    class PointShape {
        +Draw(g, rubber)
    }
    class LineShape {
        +Draw(g, rubber)
    }
    class RectangleShape {
        +isFilled : bool
        +Draw(g, rubber)
    }
    class EllipseShape {
        +Draw(g, rubber)
    }
    class NodeLineShape {
        +Draw(g, rubber)
    }
    class CubeCascadeShape {
        +Draw(g, rubber)
    }
 
    Form1 --> MyEditor : editor
    MyEditor ..> Form1 : подія TypeChanged
    MyEditor --> ShapeType : currentType
    MyEditor o-- "0..120" Shape : shapes
 
    Shape <|-- PointShape
    Shape <|-- LineShape
    Shape <|-- RectangleShape
    Shape <|-- EllipseShape
    Shape <|-- NodeLineShape
    Shape <|-- CubeCascadeShape
 
    NodeLineShape ..> LineShape : 1 лінія
    NodeLineShape ..> EllipseShape : 2 кружечки
    CubeCascadeShape ..> RectangleShape : 2 грані
    CubeCascadeShape ..> LineShape : 4 ребра
```
