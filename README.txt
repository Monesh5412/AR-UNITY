Topic:
	AR HOME Decor

Device Use:
	Desktop Windows10
	AMD Ryzen 5 5500G Whitout Graphics

Unity Version:
	First I have Use Unity6 Some issues will occure
	Then in Use Unity 2021.3.18f1

Implemented Features:
	 (Import - AR Foundation,ARCore XR Plugin.XR Interaction Toolkit)
   	1.AR Session and XR Origin are in the scene, meaning AR tracking and camera handling 
are configured and AR Plane Manager atteched Prefab.
	2.AR Raycast Manager (inside XR Origin) is being used for hit detection on planes.
       	3.AR Placement Interactable atteched the placement prefab change to Everything.
	4.Hierachy add Canva use for buttons.I Create the HomeButton to Back to the MainMenu Screen
Delete Button also add to OnClick method to call.
	5.Create the Scenes MainMenu.Add a Canva to Create a Button to AR screen atteched the Script OnClick Function call.
	6.Import the Chair object in Prefab Create a Transparent 3D Object.Atteched in 
                           • AR Selection Interactable
	           • AR Rotation Interactable
	           • AR Translation Interactable
  	           • AR Scale Interactable	
	7.Built to Default and Debugging Devices also add Simulator & Remove Vulkan .
Issues:
	Unity6 - AR Foundation & XR Interaction Toolkit import issues
	Missing the 
	           • AR Selection Interactable
	           • AR Rotation Interactable
	           • AR Translation Interactable
  	           • AR Scale Interactable	
	           • AR Annotation Interactable & XR Origin
	Prefab - How many time i click the screen how many create a prefab.			