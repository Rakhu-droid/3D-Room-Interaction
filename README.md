# 3D Room Interaction
Made with Unity3D

Changing colors of wall 


**** Open SampleScene for demo ****


1. Create Empty cube object
2. Attach WallSelectable Script to cube 
3. Create a new material and assign that material to your cube object


// Input and managing selections

Create Empty GameObject and attach SelectionManager.cs

Create a Canvas (Screen Space - Overlay) named UI.

Add a Panel 

Inside panel add:

Slider named SliderR (label it R)

Slider named SliderG (label it G)

Slider named SliderB (label it B)

Image named Preview (shows current color)

Button named ApplyButton (text: Apply color)

Create an empty GameObject UIManager and attach ColorPickerUI script, then assign the UI references in inspector.
