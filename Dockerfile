# escape=`

# ==========================================
# Stage 1: Build Stage
# ==========================================
FROM mcr.microsoft.com/dotnet/framework/sdk:4.8 AS build
WORKDIR /app

# Copy the entire solution and project files
COPY . .

# Khôi phục các thư viện NuGet (dùng nuget.exe có sẵn trong thư mục nếu cần, hoặc mặc định của SDK)
RUN nuget restore CoreSystem.sln

# Build và Publish dự án web (PTE01) ra thư mục c:\out
RUN msbuild PTE01\PTE01.csproj /p:Configuration=Release /p:DeployOnBuild=true /p:WebPublishMethod=FileSystem /p:publishUrl=c:\out

# ==========================================
# Stage 2: Runtime Stage
# ==========================================
FROM mcr.microsoft.com/dotnet/framework/aspnet:4.8 AS runtime
WORKDIR /inetpub/wwwroot

# Xóa các file mặc định của IIS
RUN powershell -NoProfile -Command Remove-Item -Recurse C:\inetpub\wwwroot\*

# Copy code đã được publish từ Build Stage sang Runtime Stage
COPY --from=build c:\out .

# Mở port 80 để truy cập ứng dụng
EXPOSE 80
