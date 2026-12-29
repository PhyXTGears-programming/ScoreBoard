extends TextureRect

@export var feed_name : String

var camera_extension : CameraServerExtension

var camera_feed : CameraFeed

func _ready() -> void:
    camera_extension = CameraServerExtension.new()

    CameraServer.monitoring_feeds = true

    var feeds: Array[CameraFeed] = CameraServer.feeds()

    if feeds.size() > 0:
        print("************ Camera Feed List ************")
        for feed in feeds:
            print(feed.get_name())
            print("Camera: ", feed.get_name(), ", format: ", _get_format_name(feed))
        print("************ Detected ", feeds.size(), " available camera feed(s) ************")
    else:
        printerr("No camera feeds detected")
    
    if camera_extension.permission_granted():
        _process_feeds(CameraServer.feeds())
    else:
        var _on_permission_request_result = func(allowed: bool) -> void:
            if allowed: _process_feeds(CameraServer.feeds())
            else: printerr("Camera access not granted")
            
        camera_extension.permission_result.connect(_on_permission_request_result)
        camera_extension.request_permission()

    if camera_feed == null:
        printerr("Unable to initialize camera feed")
        return
    
    camera_feed.feed_is_active = true

    print("Using camera: ", feed_name, " (", camera_feed, ")")
    
    var shader : ShaderMaterial = material as ShaderMaterial

    var camera_tex: CameraTexture = CameraTexture.new()
        
    camera_tex.camera_is_active = true
    camera_tex.camera_feed_id = camera_feed.get_id()

    var type : int = camera_feed.get_datatype();

    # Clear steal textures
    shader.set_shader_parameter("camera_rgba", null)
    shader.set_shader_parameter("camera_yCbCr", null)
    shader.set_shader_parameter("camera_y", null)
    shader.set_shader_parameter("camera_CbCr", null)
    shader.set_shader_parameter("camera_external", null);
    shader.set_shader_parameter("camera_format", CameraFeed.FEED_NOIMAGE)

    match type:
        CameraFeed.FEED_RGB:
            var camera_tex_rgba : CameraTexture = camera_tex.duplicate()
        
            camera_tex_rgba.which_feed = CameraServer.FEED_RGBA_IMAGE

            shader.set_shader_parameter("camera_rgba", camera_tex_rgba)
            shader.set_shader_parameter("camera_format", CameraFeed.FEED_RGB)
        
        CameraFeed.FEED_YCBCR:
            var camera_tex_yCbCr : CameraTexture = camera_tex.duplicate()
        
            camera_tex_yCbCr.which_feed = CameraServer.FEED_YCBCR_IMAGE

            shader.set_shader_parameter("camera_yCbCr", camera_tex_yCbCr)
            shader.set_shader_parameter("camera_format", CameraFeed.FEED_YCBCR)

        CameraFeed.FEED_YCBCR_SEP:
            var camera_tex_y : CameraTexture = camera_tex.duplicate()
            var camera_tex_CbCr : CameraTexture = camera_tex.duplicate()
        
            camera_tex_y.which_feed = CameraServer.FEED_Y_IMAGE
            camera_tex_CbCr.which_feed = CameraServer.FEED_CBCR_IMAGE

            shader.set_shader_parameter("camera_y", camera_tex_y)
            shader.set_shader_parameter("camera_CbCr", camera_tex_CbCr)
            shader.set_shader_parameter("camera_format", CameraFeed.FEED_YCBCR_SEP)
        
        CameraFeed.FEED_EXTERNAL:
            # No processing thats done externally
            shader.set_shader_parameter("camera_external", camera_tex.duplicate());
            shader.set_shader_parameter("camera_format", CameraFeed.FEED_EXTERNAL)

        CameraFeed.FEED_NOIMAGE:
            pass # Do nothing

        _:
            print("Format: ", type, " is unsupported") # Unsupported
    



func _process_feeds(feeds : Array[CameraFeed]) -> void:
    for feed : CameraFeed in feeds:
        if feed.get_name() == feed_name:
            camera_feed = feed
            break

func _get_format_name(feed : CameraFeed) -> String:
    match feed.get_datatype():
        CameraFeed.FEED_RGB:
            return "RGB"

        CameraFeed.FEED_YCBCR:
            return"Combined YCbCr"

        CameraFeed.FEED_YCBCR_SEP:
            return"Separate YCbCr"

        CameraFeed.FEED_EXTERNAL:
            return"External texture"

        CameraFeed.FEED_NOIMAGE:
            return "No image"
    
    return "No image"
