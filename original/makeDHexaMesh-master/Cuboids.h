#ifndef DBLDEF_CUBOIDS
#define DBLDEF_CUBOIDS

#include "CommonParameters.h"
#include <fstream>
#include <iostream>
#include <string>

// Class of the cuboids deciding maximum edge length
class Cuboids{

public:
	// Constructer
	Cuboids();

	// Destructer
	~Cuboids();

	// Read parameters
	void readParameters(std::ifstream& ifs);

	// Calculate maximum horizontal length of the specified point
	double calcMaximumEdgeLengthHorizontal( const CommonParameters::XYZ& coord ) const;

	// Calculate maximum horizontal length of the specified point
	double calcMaximumEdgeLengthVertical( const CommonParameters::XYZ& coord ) const;

private:
	enum TypeID{
		EARTH = 0,
		AIR = 1
	};

	// Copy constructer
	Cuboids(const Cuboids& rhs);

	// Assignment operator
	Cuboids& operator=(const Cuboids& rhs);

	// Center coord
	CommonParameters::XYZ m_centerCoord;

	// Rotation angle of elliptical fine zone in X-Y plane
	double m_rotationAngle;

	// Total number of ellipsoids
	int m_numCuboids;

	// Length along x-axis
	double* m_lengthX;

	// Length along y-axis
	double* m_lengthY;

	// Length along z-axis
	double* m_lengthZ;

	// Maximum horizontal edge length within ellipsoids
	double* m_edgeLengthHorizontal;

	// Maximum vertical edge length within ellipsoids
	double* m_edgeLengthVertical;

	// Get total number of cuboids
	int getNumOfCuboids() const;

	// Check whether specified point is located in the cuboid
	bool locateInCuboids( const CommonParameters::XYZ& coord, const int iCuboid ) const;

};

#endif
