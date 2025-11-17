#include <iostream>
#include "CommonParameters.h"
#include "MeshGenerationDHexa.h"

int main(){

	std::cout << "Start Mesh Generation. Version " << CommonParameters::version << std::endl;

	MeshGenerationDHexa* meshGen = new MeshGenerationDHexa;
	meshGen->readInputFile(); // Read data from input file

	meshGen->calcInitialMeshData(); // Generate mesh data
	meshGen->calcResisivityDistributionForInitialMesh();
#ifdef _DEBUG_WRITE
	meshGen->outputVTK("MeshData_Init.vtk"); // Output VTK file
#endif

	meshGen->partitionMesh();
#ifdef _MERGE
	meshGen->mergeNodes();
#endif
	std::set<int> elemsSeaToLand;
	meshGen->includeTopography(elemsSeaToLand);
	meshGen->removeInactiveElements();

	meshGen->checkWhetherEachParameterCellContainsAtLeastOneActiveElement();

	meshGen->outputMeshData(); // Output mesh data
	meshGen->outputResistivityData();
	meshGen->outputVTK("MeshData.vtk"); // Output VTK file
	delete meshGen;

	std::cout << "End Mesh Generation." << std::endl;

}
