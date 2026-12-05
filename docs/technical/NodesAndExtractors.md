Resource Nodes are meant to be generated on the map and be a passive source of income. Resource Extractors are the structures that are placed onto these nodes that produce materials. When you click a Node, you get a prompt to build and extractor with yes or no
If you press yes, an Extractor is made which periodically generates the resource. If you press no, the prompt vanishes and nothing happens.

Made up of three scripts: ClickBehavior, ExtractorPopupManager, ResourceGeneration

ClickBehavior is attached to the Nodes. It utilizes Unity’s built-in OnMouseDown to fire a function from the ExtractorPopupManager script to make the prompt appear.

ExtractorPopupManager is the primary manager that manages the creation of Extractors. It manages the appearance of the prompt, as well as what happens when you click each button. It is attached to the game canvas.

ResourceGeneration is attached to the Extractors. It utilizes a Coroutine to make the loop that causes the amount of resources to increment when they are gained.
