#ifndef DBLDEF_UTIL
#define DBLDEF_UTIL

#include <iostream>
#include <string>
#include <algorithm>
#include <vector>

#include "CommonParameters.h"

namespace Util{

// Calculate length between inputted two coordinates
double calcLength( const CommonParameters::XY& coord0, const CommonParameters::XY& coord1 );

// Calculate length between inputted two coordinates
double calcLength( const CommonParameters::XYZ& coord0, const CommonParameters::XYZ& coord1 );

// Average two coordinates
CommonParameters::XYZ averageTwoCoords( const CommonParameters::XYZ& coord1, const CommonParameters::XYZ& coord2 );

// Check whether the location of the two points are same
bool isSameLocation( const CommonParameters::XYZ& coord1, const CommonParameters::XYZ& coord2 );

}

#endif
