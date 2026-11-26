``` mermaid 
classDiagram
    class Form1 {
        -editor : MyEditor
        +Form1_MouseDown()
        +Form1_MouseMove()
        +Form1_MouseUp()
        #OnPaint(e : PaintEventArgs)
        -ShapeTool_Click(sender, e)
        -Editor_TypeChanged(sender, e)
        -UpdateToolChecks()
        -objectToolStripMenuItem_DropDownOpening()
    }

    class MyEditor {
        -shapes : Shape[120]
        -count : int
        -current : Shape?
        -drawing : bool
        -currentType : ShapeType
        -factories : словник фабрик фігур
        +event TypeChanged
        +CurrentType : ShapeType
        +MouseDown(x, y)
        +MouseUp(x, y)
        +MouseMove(x, y) bool
        +Draw(g : Graphics)
    }

    class ShapeType {
        <<enumeration>>
        Point
        Line
        Rectangle
        Ellipse
    }

    class Shape {
        <<abstract>>
        +X1, Y1, X2, Y2 : int
        +Draw(g, rubber)*
    }

    class PointShape {
        +Draw(g, rubber)
    }

    class LineShape {
        +Draw(g, rubber)
    }

    class RectangleShape {
        +Draw(g, rubber)
    }

    class EllipseShape {
        +Draw(g, rubber)
    }

    Form1 --> MyEditor : editor
    MyEditor ..> Form1 : подія TypeChanged
    MyEditor --> ShapeType
    MyEditor o-- "0..120" Shape : shapes

    Shape <|-- PointShape
    Shape <|-- LineShape
    Shape <|-- RectangleShape
    Shape <|-- EllipseShape

    note for Shape "rubber = true: гумовий слід під час малювання, прямокутник без заливки"
    note for PointShape "заповнене коло 4x4"
    note for LineShape "відрізок між точками"
    note for RectangleShape "біла заливка, контур"
    note for EllipseShape "від центру (X1, Y1)"
    ```

    
