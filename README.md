# 🌱 Foodprint AI - Carbon Footprint Estimator

A backend API service that estimates the carbon footprint of food dishes using AI-powered ingredient analysis and computer vision.

## 🚀 Features

- **Text-based estimation**: Input dish names to get carbon footprint analysis
- **Image-based estimation**: Upload food images for automatic dish recognition
- **AI-powered**: Uses OpenAI GPT-4 for ingredient inference and GPT-4V for image recognition
- **RESTful API**: Clean, well-documented endpoints
- **Swagger Documentation**: Interactive API documentation
- **Fallback system**: Mock data when AI services are unavailable

## 📋 API Endpoints

### POST /api/estimate/estimate
Estimates carbon footprint from dish name.

**Request:**
```json
{
  "dish": "Chicken Biryani"
}
```

**Response:**
```json
{
  "dish": "Chicken Biryani",
  "estimatedCarbonKg": 4.2,
  "ingredients": [
    { "name": "Rice", "carbonKg": 1.1 },
    { "name": "Chicken", "carbonKg": 2.5 },
    { "name": "Spices", "carbonKg": 0.2 },
    { "name": "Oil", "carbonKg": 0.4 }
  ]
}
```

### POST /api/estimate/estimate/image
Estimates carbon footprint from uploaded image.

**Request:** Multipart form-data with image file

**Response:** Same format as text-based endpoint

## 🛠️ Setup Instructions

### Prerequisites
- .NET 8.0 SDK
- OpenAI API key

### Local Development

1. **Clone the repository**
```bash
git clone <your-repo-url>
cd FoodprintEstimator
```

2. **Configure OpenAI API Key**
   
   Option A: Update `appsettings.json`
   ```json
   {
     "OpenAI": {
       "ApiKey": "your-actual-openai-api-key"
     }
   }
   ```
   
   Option B: Set environment variable
   ```bash
   set OPENAI_API_KEY=your-actual-openai-api-key
   ```

3. **Restore packages**
```bash
dotnet restore
```

4. **Run the application**
```bash
dotnet run
```

5. **Access the API**
   - API: `https://localhost:7185`
   - Swagger UI: `https://localhost:7185/swagger`

## 🐳 Docker Support

### Build Docker Image
```bash
docker build -t foodprint-estimator .
```

### Run with Docker
```bash
docker run -p 8080:80 -e OpenAI__ApiKey=your-api-key foodprint-estimator
```

## 🏗️ Architecture

### Project Structure
```
FoodprintEstimator/
├── Controllers/
│   ├── EstimateController.cs    # Main API endpoints
│   └── WeatherForecastController.cs
├── Models/
│   ├── EstimateRequest.cs       # Request DTOs
│   ├── EstimateResponse.cs      # Response DTOs
│   └── IngredientCarbon.cs      # Ingredient model
├── Services/
│   ├── IngredientService.cs     # AI ingredient analysis
│   ├── VisionService.cs         # AI image recognition
│   └── CarbonService.cs         # Carbon footprint calculation
└── Program.cs                   # DI configuration
```

### Key Design Decisions

1. **Dependency Injection**: Services are registered as singletons for performance
2. **Async/Await**: All AI operations are asynchronous for better scalability
3. **Fallback Strategy**: Mock data ensures API reliability when AI services fail
4. **Separation of Concerns**: Clear separation between AI services and business logic
5. **Configuration-based**: API keys managed through configuration system

## 🧪 Example Requests

### cURL Examples

**Text-based estimation:**
```bash
curl -X POST "https://localhost:7185/api/estimate/estimate" \
     -H "Content-Type: application/json" \
     -d '{"dish": "Margherita Pizza"}'
```

**Image-based estimation:**
```bash
curl -X POST "https://localhost:7185/api/estimate/estimate/image" \
     -H "Content-Type: multipart/form-data" \
     -F "file=@pizza.jpg"
```

## ⚠️ Assumptions & Limitations

### Current Limitations
- **Carbon values**: Uses simplified carbon footprint estimates
- **Ingredient mapping**: Limited to common ingredients in carbon database
- **Image formats**: Supports common image formats (JPEG, PNG)
- **File size**: No explicit file size limits implemented
- **Rate limiting**: No API rate limiting implemented

### AI Service Dependencies
- Requires active OpenAI API key with available quota for full functionality
- Falls back to mock data when AI services are unavailable or quota exceeded
- Network connectivity required for AI features
- **Note**: Demo may show fallback responses due to API quota limits

## 🚀 Production Considerations

### Security
- [ ] **API Authentication**: Implement JWT or API key authentication
- [ ] **Input validation**: Enhanced validation for file uploads and text input
- [ ] **Rate limiting**: Implement rate limiting to prevent abuse
- [ ] **CORS policy**: Configure appropriate CORS settings

### Scalability
- [ ] **Caching**: Add Redis caching for frequently requested dishes
- [ ] **Database**: Replace in-memory carbon values with persistent database
- [ ] **Load balancing**: Configure for multiple instances
- [ ] **Async processing**: Queue system for heavy image processing

### Monitoring & Logging
- [ ] **Application Insights**: Add telemetry and monitoring
- [ ] **Structured logging**: Implement structured logging with Serilog
- [ ] **Health checks**: Add health check endpoints
- [ ] **Metrics**: Track API usage and performance metrics

### Data Management
- [ ] **Carbon database**: Integrate with real carbon footprint databases
- [ ] **Ingredient normalization**: Improve ingredient name standardization
- [ ] **Regional variations**: Account for regional carbon footprint differences

## 🔧 Technology Stack

- **Framework**: ASP.NET Core 8.0
- **AI Services**: OpenAI GPT-4 & GPT-4V
- **Documentation**: Swagger/OpenAPI
- **Database**: Entity Framework Core (configured, not actively used)
- **Containerization**: Docker support

## 📝 Testing

### Manual Testing
Use the Swagger UI at `/swagger` to test endpoints interactively.

### Automated Testing (Future Enhancement)
- Unit tests for services
- Integration tests for API endpoints
- Load testing for performance validation

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests if applicable
5. Submit a pull request

## 📄 License

This project is part of the Reewild take-home challenge.

---

**Built with ❤️ for sustainable food choices** 🌱
