# 🧪 Edge Case Testing Guide

## **Text-Based Endpoint Edge Cases**

### 1. **Empty/Null Inputs**
```bash
# Empty dish name
curl -X POST "https://localhost:7185/api/estimate/estimate" \
     -H "Content-Type: application/json" \
     -d '{"dish": ""}'

# Null dish name
curl -X POST "https://localhost:7185/api/estimate/estimate" \
     -H "Content-Type: application/json" \
     -d '{"dish": null}'

# Missing dish property
curl -X POST "https://localhost:7185/api/estimate/estimate" \
     -H "Content-Type: application/json" \
     -d '{}'
```

### 2. **Special Characters & Encoding**
```bash
# Unicode characters
curl -X POST "https://localhost:7185/api/estimate/estimate" \
     -H "Content-Type: application/json" \
     -d '{"dish": "🍕 Pizza with 🧄 garlic"}'

# SQL injection attempt
curl -X POST "https://localhost:7185/api/estimate/estimate" \
     -H "Content-Type: application/json" \
     -d '{"dish": "Pizza; DROP TABLE dishes;--"}'

# XSS attempt
curl -X POST "https://localhost:7185/api/estimate/estimate" \
     -H "Content-Type: application/json" \
     -d '{"dish": "<script>alert(\"xss\")</script>"}'

# Very long string
curl -X POST "https://localhost:7185/api/estimate/estimate" \
     -H "Content-Type: application/json" \
     -d '{"dish": "'$(python -c "print('A' * 10000)")'"}'
```

### 3. **Unusual Food Names**
```bash
# Non-existent dish
curl -X POST "https://localhost:7185/api/estimate/estimate" \
     -H "Content-Type: application/json" \
     -d '{"dish": "Quantum Spaghetti with Dark Matter Sauce"}'

# Misspelled dish
curl -X POST "https://localhost:7185/api/estimate/estimate" \
     -H "Content-Type: application/json" \
     -d '{"dish": "Chiken Bryani"}'

# Mixed languages
curl -X POST "https://localhost:7185/api/estimate/estimate" \
     -H "Content-Type: application/json" \
     -d '{"dish": "Chicken Biryani चिकन बिरयानी"}'

# Numbers and symbols
curl -X POST "https://localhost:7185/api/estimate/estimate" \
     -H "Content-Type: application/json" \
     -d '{"dish": "Pizza123!@#$%^&*()"}'
```

## **Image-Based Endpoint Edge Cases**

### 1. **Invalid Files**
```bash
# Empty file
touch empty.jpg
curl -X POST "https://localhost:7185/api/estimate/estimate/image" \
     -F "file=@empty.jpg"

# Text file with image extension
echo "This is not an image" > fake.jpg
curl -X POST "https://localhost:7185/api/estimate/estimate/image" \
     -F "file=@fake.jpg"

# Very large file (create 50MB file)
dd if=/dev/zero of=large.jpg bs=1M count=50
curl -X POST "https://localhost:7185/api/estimate/estimate/image" \
     -F "file=@large.jpg"

# No file provided
curl -X POST "https://localhost:7185/api/estimate/estimate/image" \
     -F "file="
```

### 2. **Unusual Image Content**
```bash
# Non-food image (upload a random image)
curl -X POST "https://localhost:7185/api/estimate/estimate/image" \
     -F "file=@landscape.jpg"

# Corrupted image
curl -X POST "https://localhost:7185/api/estimate/estimate/image" \
     -F "file=@corrupted.jpg"

# Multiple food items in one image
curl -X POST "https://localhost:7185/api/estimate/estimate/image" \
     -F "file=@buffet.jpg"
```

## **Malformed Requests**

### 1. **Invalid JSON**
```bash
# Malformed JSON
curl -X POST "https://localhost:7185/api/estimate/estimate" \
     -H "Content-Type: application/json" \
     -d '{"dish": "Pizza"'

# Invalid content type
curl -X POST "https://localhost:7185/api/estimate/estimate" \
     -H "Content-Type: text/plain" \
     -d 'Pizza'

# Wrong HTTP method
curl -X GET "https://localhost:7185/api/estimate/estimate" \
     -H "Content-Type: application/json" \
     -d '{"dish": "Pizza"}'
```

## **Automated Testing Script**

Create a PowerShell script to test multiple edge cases:

```powershell
# edge-case-test.ps1
$baseUrl = "https://localhost:7185/api/estimate"

# Test cases
$testCases = @(
    @{ name = "Empty dish"; data = '{"dish": ""}' },
    @{ name = "Null dish"; data = '{"dish": null}' },
    @{ name = "Unicode dish"; data = '{"dish": "🍕 Pizza"}' },
    @{ name = "Very long dish"; data = '{"dish": "' + ("A" * 1000) + '"}' },
    @{ name = "SQL injection"; data = '{"dish": "Pizza; DROP TABLE dishes;--"}' },
    @{ name = "Non-existent dish"; data = '{"dish": "Quantum Spaghetti"}' }
)

foreach ($test in $testCases) {
    Write-Host "Testing: $($test.name)" -ForegroundColor Yellow
    try {
        $response = Invoke-RestMethod -Uri "$baseUrl/estimate" -Method Post -Body $test.data -ContentType "application/json"
        Write-Host "✅ Success: $($response.dish)" -ForegroundColor Green
    }
    catch {
        Write-Host "❌ Error: $($_.Exception.Message)" -ForegroundColor Red
    }
    Write-Host "---"
}
```

## **Expected Behaviors**

### ✅ **Good Edge Case Handling**
- Empty inputs return appropriate error messages
- Invalid files are rejected gracefully
- Long strings are handled without crashes
- Special characters don't break the system
- Non-food images return reasonable responses

### ❌ **Bad Edge Case Handling**
- Application crashes on invalid input
- SQL injection vulnerabilities
- Memory exhaustion on large inputs
- Unhandled exceptions bubble up
- Security vulnerabilities exposed

## **Testing Checklist**

- [ ] Empty/null inputs
- [ ] Very long strings (>10KB)
- [ ] Special characters and Unicode
- [ ] Invalid file formats
- [ ] Large file uploads (>50MB)
- [ ] Malformed JSON requests
- [ ] Non-food images
- [ ] Multiple concurrent requests
- [ ] Invalid HTTP methods
- [ ] Missing required headers

## **Swagger UI Testing**

1. Navigate to `https://localhost:7185/swagger`
2. Use the "Try it out" feature
3. Test each endpoint with edge cases
4. Check response codes and error messages

## **Monitoring During Tests**

Watch for:
- **Memory usage** spikes
- **CPU usage** during processing
- **Response times** for edge cases
- **Error logs** in console output
- **Exception handling** behavior
