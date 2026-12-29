shader_type canvas_item;

// GDShaders do not have enums
/*
	0 = No Image (Won't render anything)
	1 = RGBA
	2 = YCbCr (combined)
	3 = YCbCrSep (separate)
	4 = External
*/
uniform int camera_format  : hint_enum("No Image", "RGBA", "YCbCR", "YCbCrSep", "External") = 0;

// Textures
uniform sampler2D camera_y;
uniform sampler2D camera_CbCr;

uniform sampler2D camera_yCbCr;

uniform sampler2D camera_rgba;

uniform sampler2D camera_external;

// Color conversion
uniform bool use_bt709 = true;

vec3 yCbcr_to_rgb(vec3 ycbcr) {
	float y = ycbcr.x;
	float cb = ycbcr.y - 0.5;
	float cr = ycbcr.z - 0.5;

	if (use_bt709) {
		return vec3(
			y + 1.57481 * cr,
			y - 0.18732 * cb - 0.46813 * cr,
			y + 1.85560 * cb
		);
	}

	// BT.601
	return vec3(
		y + 1.40200 * cr,
		y - 0.34414 * cb - 0.71414 * cr,
		y + 1.77200 * cb
	);
}

void fragment() {
	vec4 result = vec4(0.0f, 0.0f, 0.0f, 1.0f);

	if (camera_format == 1) {
		// RGB
		result = texture(camera_rgba, UV);
	}
	else if (camera_format == 2) {
		// Combined YCbCr
		vec3 yCbcr = texture(camera_yCbCr, UV).rgb;
		result = vec4(yCbcr_to_rgb(yCbcr), 1.0);
	}
	else if (camera_format == 3) {
		// Separate YCbCr
		float y = texture(camera_y, UV).r;
		vec2 cbcr = texture(camera_yCbCr, UV).rg;

		result = vec4(
			yCbcr_to_rgb(vec3(y, cbcr)),
			1.0
		);
	}
	else if (camera_format == 4) {
		// External textures require platform-specific handling.
		result = texture(camera_external, UV);
	}
	else if (camera_format == 0) {
		result = texture(TEXTURE, UV);
	}
	else {
		// Unsupported format
	}

	COLOR = result;
}
