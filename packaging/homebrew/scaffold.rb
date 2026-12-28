class Scaffold < Formula
  desc "CLI universel pour générer des projets dans tous les langages"
  homepage "https://github.com/akaletekoffilevis/Scaffolder-CLI"
  version "2.7.0"
  license "MIT"

  on_macos do
    if Hardware::CPU.arm?
      url "https://github.com/akaletekoffilevis/Scaffolder-CLI/releases/download/v2.7.0/scaffold-osx-arm64.tar.gz"
      sha256 "60cf006320a6d47a2c46acc7c716937a96005e7904268b64e417058347200cd8"
    else
      url "https://github.com/akaletekoffilevis/Scaffolder-CLI/releases/download/v2.7.0/scaffold-osx-x64.tar.gz"
      sha256 "a3351da0053adf425fd813c6c7020ab93005ce8e751c52901294dedcc4a4b1d8"
    end
  end

  on_linux do
    if Hardware::CPU.arm?
      url "https://github.com/akaletekoffilevis/Scaffolder-CLI/releases/download/v2.7.0/scaffold-linux-arm64.tar.gz"
      sha256 "fcb71b306504dd6954df00fa2810c0b0a4385af6715c56232eb2ee5d77cef653"
    else
      url "https://github.com/akaletekoffilevis/Scaffolder-CLI/releases/download/v2.7.0/scaffold-linux-x64.tar.gz"
      sha256 "dfde812c6010c4d3a89d1acc3dbca833153c929a4996a8db3ba006128ff3db1d"
    end
  end

  def install
    bin.install "scaffold"
  end

  test do
    system "#{bin}/scaffold", "--version"
  end
end
