file(GLOB SOURCES "*.cpp")
file(GLOB HEADERS "*.h")
add_library(twsapi STATIC ${SOURCES})
# On Windows (including MinGW), link against Winsock 2
if( WIN32 )
    target_link_libraries( twsapi
        PUBLIC
        ws2_32
    )
endif()
if( MSVC )
    target_compile_options( twsapi PRIVATE /W3 )
else()
    target_compile_options( twsapi PRIVATE -Wall -Wextra -pedantic -Wno-unused-parameter )
endif()
set_target_properties(twsapi
    PROPERTIES
    PREFIX "lib"
    ARCHIVE_OUTPUT_DIRECTORY "${CMAKE_BINARY_DIR}/lib"
)
install(TARGETS twsapi
    EXPORT twsapi-targets
    PUBLIC_HEADER DESTINATION include/tws-api
    ARCHIVE DESTINATION lib 
    LIBRARY DESTINATION lib
    RUNTIME DESTINATION bin
)
install(FILES 
    ${HEADERS} 
    DESTINATION 
    include/tws-api
)
install(EXPORT twsapi-targets
    NAMESPACE twsapi::
    FILE twsapi-config.cmake
    DESTINATION lib/cmake/twsapi
)