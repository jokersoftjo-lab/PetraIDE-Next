#include "pch.h"
#include <string>
#include <sstream>
#pragma execution_character_set("utf-8")
using namespace std;

extern "C" __declspec(dllexport)
const char* RunCode(const char* code)
{
    static std::string output;
    output.clear();

    std::string input(code);
    std::stringstream ss(input);
    std::string line;

    while (getline(ss, line))
    {
        if (line.find("اطبع") != std::string::npos)
        {
            size_t start = line.find("\"");
            size_t end = line.rfind("\"");

            if (start != std::string::npos && end != std::string::npos && end > start)
            {
                std::string text = line.substr(start + 1, end - start - 1);
                output += text + "\n";
            }
        }
        else if (!line.empty())
        {
            output += "أمر غير معروف: " + line + "\n";
        }
    }

    return output.c_str();
}