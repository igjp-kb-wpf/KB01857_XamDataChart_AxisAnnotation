# XamDataChart – ValueOverlayなどで線を引きました。その値を表示させたいです。

XamDataChart で `ValueOverlay` や `CrosshairLayer` が描く線の位置の値を、軸の脇に表示するサンプルです。
`IsAxisAnnotationEnabled` を `True` にすると、線の値が軸の注釈 (アノテーション) として表示されます。
注釈の枠線、文字色、背景色は、`AxisAnnotation*` プロパティで変更できます。

詳しい解説は、KB 記事「[XamDataChart – ValueOverlayなどで線を引きました。その値を表示させたいです。](https://kb.jp.infragistics.com/?p=1857)」を参照してください。

## ポイント

- [MainWindow.xaml](KB1857_XamDataChart_AxisAnnotation/MainWindow.xaml): `ValueOverlay` (Y 軸の値 55 の横線) と `CrosshairLayer` に `IsAxisAnnotationEnabled="True"` を指定し、注釈の色を設定しています。
- [MainWindowViewModel.cs](KB1857_XamDataChart_AxisAnnotation/MainWindowViewModel.cs): `ColumnSeries` に表示する、10 件のサンプルデータを作っています。

## 実行方法

Visual Studio でソリューション `KB1857_XamDataChart_AxisAnnotation.sln` を開いて実行してください。
ターゲットフレームワークは .NET Framework 4.7.2 で、Infragistics WPF 19.2 のアセンブリ (`InfragisticsWPF4.*`) を参照しています。Infragistics のアセンブリはリポジトリに含めていないため、Ultimate UI for WPF をインストールするなどして、参照を解決してください。

## ライセンス

このリポジトリは Unlicense で公開されています。詳細は [LICENSE](LICENSE) を参照してください。
