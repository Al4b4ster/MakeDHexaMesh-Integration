#ifndef DBLDEF_OBSERVATION_LINE
#define DBLDEF_OBSERVATION_LINE

#include <fstream>
#include <iostream>
#include <map>
#include "CommonParameters.h"
#include "ObservationPoint.h"

// Class of observation line
class ObservationLine{

public:
	// Default Constructer
	ObservationLine();

	// Destructer
	~ObservationLine();

	// Calculate maximum horizontal length
	double calcMaximumHorizontalLength( const CommonParameters::XYZ& coord ) const;

	// Calculate maximum vertical length
	double calcMaximumVerticalLength( const CommonParameters::XYZ& coord ) const;
	
	// Read data of observation points consisting line from input file
	void readObservationLineData( std::ifstream& ifs );

	//// Judge the distance between the observation station and the specified point is lower than threshold value
	//bool judgeDistanceObsSiteAndPointLowerThanThreshold( const CommonParameters::XYZ& coord, const double threshold ) const;

private:
	// Copy constructer
	ObservationLine(const ObservationLine& rhs);

	// Assignment operator
	ObservationLine& operator=(ObservationLine& rhs);

	// Pair of the points
	CommonParameters::XYZ m_endPoints[2];

	// Total number of layers
	int m_numLayers;

	// Radius for local mesh control
	double* m_radius;

	// Maximum horizontal edge length within layer around the line
	double* m_maxEdgeLengthHorizontal;

	// Maximum vertical edge length within layer around the line
	double* m_maxEdgeLengthVertical;

};

#endif
