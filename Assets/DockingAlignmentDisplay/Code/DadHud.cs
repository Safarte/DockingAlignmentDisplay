/* Docking Alignment Display
 * Original work Copyright (C) 2026 Safarte
 * Compatibility UI contributions licensed under the MIT license in LICENSE.
 */

using UnityEngine;
using UnityEngine.UIElements;

namespace DockingAlignmentDisplay
{
    // Explicit runtime layout for the PanelRenderer API; no dependency on obsolete USS assets.
    internal static class DadHud
    {
        private static readonly Color Grid = (Color)new Color32(73,80,104,255);
        private static readonly Color Text = (Color)new Color32(208,219,230,255);
        private static readonly Color Green = (Color)new Color32(0,255,102,255);
        private static readonly Color Gold = (Color)new Color32(230,190,40,255);
        private static VisualElement Box(string name, float left, float top, float width, float height)
        {
            var e=new VisualElement {name=name};
            e.style.position=Position.Absolute;
            e.style.left=left; e.style.top=top; e.style.width=width; e.style.height=height;
            return e;
        }
        private static Label LabelAt(string name,string text,float left,float top,float width,float height,Color color,int size=12)
        {
            var l=new Label(text){name=name}; l.style.position=Position.Absolute; l.style.left=left;
            l.style.top=top; l.style.width=width; l.style.height=height; l.style.color=color; l.style.fontSize=size;
            return l;
        }
        private static void Outline(VisualElement e,Color color,float radius=0)
        {
            e.style.borderTopWidth=e.style.borderBottomWidth=e.style.borderLeftWidth=e.style.borderRightWidth=1;
            e.style.borderTopColor=e.style.borderBottomColor=e.style.borderLeftColor=e.style.borderRightColor=color;
            e.style.borderTopLeftRadius=e.style.borderTopRightRadius=e.style.borderBottomLeftRadius=e.style.borderBottomRightRadius=radius;
        }
        public static VisualElement Create()
        {
            var root=new VisualElement{name="root"};
            root.style.width=340; root.style.height=406; root.style.minWidth=340; root.style.minHeight=406;
            root.style.backgroundColor=(Color)new Color32(16,23,35,255); Outline(root,Grid,5);
            root.Add(LabelAt("title","DOCKING ALIGNMENT",10,5,275,25,Text,16));
            var close=new Button{name="close-button",text="×"};
            close.style.position=Position.Absolute;close.style.left=307;close.style.top=4;close.style.width=27;close.style.height=25;
            root.Add(close);
            const float w=318,h=280,cx=w/2,cy=h/2;
            var screen=Box("screen",10,34,w,h);screen.style.backgroundColor=(Color)new Color32(5,10,17,255);screen.style.overflow=Overflow.Hidden;
            Outline(screen,Grid);root.Add(screen);
            var v=Box("crosshair-vertical",cx,0,1,h);v.style.backgroundColor=Grid;screen.Add(v);
            var ho=Box("crosshair-horizontal",0,cy,w,1);ho.style.backgroundColor=Grid;screen.Add(ho);
            for(int i=1;i<=4;i++){float rx=cx*i/4,ry=cy*i/4;var ring=Box("ring-"+i,cx-rx,cy-ry,2*rx,2*ry);Outline(ring,Grid,140);screen.Add(ring);}
            screen.Add(LabelAt("tangent-scale","m",240,cy-20,67,17,Green,10));
            for(int i=0;i<4;i++) screen.Add(LabelAt("tangent"+i,(10*(i+1)).ToString(),cx+(cx-22)*(i+1)/4,cy+4,32,16,Green,10));
            var hor=Box("tangent-hori",0,cy,w,2);hor.style.backgroundColor=Green;screen.Add(hor);
            var vert=Box("tangent-vert",cx,0,2,h);vert.style.backgroundColor=Green;screen.Add(vert);
            var cross=Box("angle-cross",cx,cy,0,0);
            var ah=Box("angle-hori",-45,0,90,2);ah.style.backgroundColor=Gold;cross.Add(ah);
            var av=Box("angle-vert",0,-42,2,84);av.style.backgroundColor=Gold;cross.Add(av);screen.Add(cross);
            var roll=Box("rotation-marker",cx,cy,0,0);roll.Add(LabelAt("rotation-marker-sprite","▲",-9,-9,18,18,Gold,14));screen.Add(roll);
            var vel=Box("tvel-marker",cx,cy,0,0);var line=Box("tvel-line",0,0,2,20);line.style.top=StyleKeyword.Auto;line.style.bottom=0;line.style.backgroundColor=Green;vel.Add(line);
            var arrow=LabelAt("tvel-arrow","▲",-6,0,14,16,Green,12);arrow.style.top=StyleKeyword.Auto;arrow.style.bottom=0;vel.Add(arrow);screen.Add(vel);
            var nt=Box("no-target",0,0,w,h);nt.style.backgroundColor=(Color)new Color32(6,12,20,245);nt.Add(LabelAt("no-target-text","SELECT A DOCKING PORT",35,125,260,24,(Color)new Color32(255,100,100,255),16));nt.style.display=DisplayStyle.None;screen.Add(nt);
            root.Add(LabelAt("cdst","CDST: --",12,320,158,19,Text));root.Add(LabelAt("cvel","CVEL: --",172,320,158,19,Text));
            root.Add(LabelAt("tofs","TOFS: --",12,342,158,19,Text));root.Add(LabelAt("tvel","TVEL: --",172,342,158,19,Text));
            root.Add(LabelAt("xy","X: --    Y: --",12,365,315,18,Green));
            root.Add(LabelAt("hint","Green: offset    Gold: angle",12,385,315,16,Text,11));
            return root;
        }
    }
}