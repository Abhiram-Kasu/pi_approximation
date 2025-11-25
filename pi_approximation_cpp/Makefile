CXX := clang++
CXXFLAGS := -std=c++17 -O3 -ffast-math -fPIC
TARGET_BASE := pi_approximation_cpp
UNAME_S := $(shell uname -s)

ifeq ($(UNAME_S),Darwin)
	TARGET := lib$(TARGET_BASE).dylib
	SHARED_FLAG := -dynamiclib
else
	TARGET := lib$(TARGET_BASE).so
	SHARED_FLAG := -shared
endif

all:
	$(MAKE) clean
	$(MAKE) $(TARGET)

$(TARGET): main.cpp
	$(CXX) $(CXXFLAGS) $(SHARED_FLAG) -o $@ $<
	mkdir -p ../pi_approximation/bin/release/net10.0/
	mkdir -p ../pi_approximation/bin/release/net10.0/osx-arm64/publish/
	cp $(TARGET) ../pi_approximation/bin/release/net10.0/
	cp $(TARGET) ../pi_approximation/bin/release/net10.0/osx-arm64/publish/
	

clean:
	rm -f lib$(TARGET_BASE).dylib lib$(TARGET_BASE).so

.PHONY: all clean
