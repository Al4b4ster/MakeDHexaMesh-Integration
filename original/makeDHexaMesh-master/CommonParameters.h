#ifndef DBLDEF_COMMON_PARAMETERS
#define DBLDEF_COMMON_PARAMETERS

namespace CommonParameters{

struct XY{
	double X;
	double Y;
};

struct XYZ{
	double X;
	double Y;
	double Z;
};

// Circular constant
const static double PI = 3.14159265359;

// Factor converting values from radians to degrees
const static double RAD2DEG = 180.0 / PI;

// Factor converting values from degrees to radians
const static double DEG2RAD = PI / 180.0;

const static double EPS = 1.0e-9;

static char programName[]="makeDHexaMesh";

static char version[]="v1.6.0";

}

#endif
