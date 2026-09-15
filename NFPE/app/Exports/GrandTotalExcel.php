<?php

namespace App\Exports;

use Maatwebsite\Excel\Concerns\FromCollection;
use Maatwebsite\Excel\Concerns\WithEvents;
use Maatwebsite\Excel\Events\AfterSheet;
use Illuminate\Support\Collection;

class GrandTotalExcel implements FromCollection, WithEvents
{
    protected $totals;
    protected $session_year;
    protected $month;

    public function __construct($totals, $session_year, $month)
    {
        $this->totals = collect($totals)->map(function ($row) {
            return [
                'serial' => $row['serial'] ?? '',
                'region_name' => $row['region_name'] ?? '',
                'distinct_name' => $row['distinct_name'] ?? '',
                'township_name' => $row['township_name'] ?? '',
                'camp_name' => $row['camp_name'] ?? '',
                'level1_count' => $row['level1_count'] ?? 0,
                'level2_count' => $row['level2_count'] ?? 0,
                'level3_count' => $row['level3_count'] ?? 0,
                'total' => ($row['level1_count'] ?? 0) + ($row['level2_count'] ?? 0) + ($row['level3_count'] ?? 0),
                'school_organization' => $row['school_organization'] ?? '',
            ];
        })
            //Sort for proper hierarchical merging
            ->sortBy([
                ['region_name', 'asc'],
                ['distinct_name', 'asc'],
                ['township_name', 'asc'],
                ['camp_name', 'asc'],
            ])
            ->values(); // reset keys

        $this->session_year = $session_year;
        $this->month = $month;
    }

    public function collection()
    {
        return new Collection($this->totals);
    }

    public function registerEvents(): array
    {
        return [
            AfterSheet::class => function (AfterSheet $event) {

                $sheet = $event->sheet->getDelegate();

                $sheet->mergeCells('A1:J1');
                $sheet->setCellValue('A1', 'ပညာရေးဝန်ကြီးဌာန၊ ကျောင်းပြင်ပနှင့်တစ်သတ်တာဦးစီးဌာန');
                $sheet->getStyle('A1')->getFont()->setBold(true)->setSize(12);
                $sheet->getRowDimension(1)->setRowHeight(25);

                $sheet->mergeCells('A2:J2');
                $sheet->setCellValue('A2', $this->session_year . ' ပညာသင်နှစ်၊ ကျောင်းပြင်ပအလယ်တန်းပညာရေး စာရင်းအချက်အလက်များ');
                $sheet->getStyle('A2')->getFont()->setBold(true)->setSize(12);
                $sheet->getRowDimension(2)->setRowHeight(25);

                $sheet->mergeCells('A3:J3');
                $sheet->setCellValue('A3', '(' . $this->month . 'လချုပ်)');
                $sheet->getStyle('A3')->getFont()->setBold(true)->setSize(12);
                $sheet->getRowDimension(3)->setRowHeight(25);

                $headings = ['စဉ်', 'တိုင်းဒေသကြီး / ပြည်နယ်', 'ခရိုင်', 'မြို့နယ်', 'စခန်း', 'ပထမဆင့်ကျောင်းသား', 'ဒုတိယဆင့်ကျောင်းသား', 'တတိယဆင့်ကျောင်းသား', 'စုစုပေါင်းကျောင်းသား', 'အဖွဲ့အစည်း'];
                $sheet->getRowDimension(4)->setRowHeight(20);
                $col = 'A';
                foreach ($headings as $heading) {
                    $sheet->setCellValue($col . '4', $heading);
                    $col++;
                }
                $sheet->getStyle('A4:J4')->getFont()->setBold(true);

                $widths = ['A' => 6, 'B' => 25, 'C' => 20, 'D' => 20, 'E' => 35, 'F' => 20, 'G' => 20, 'H' => 20, 'I' => 20, 'J' => 25];
                foreach ($widths as $col => $width) {
                    $sheet->getColumnDimension($col)->setWidth($width);
                }

                $localeIsMm = app()->getLocale() == 'mm';
                $numberConvert = function ($number) use ($localeIsMm) {
                    return $localeIsMm ? \App\Helpers\NumberHelper::ConvertNoEngToMm($number) : $number;
                };

                $rowStart = 5;
                $regionSerial = 1;

                $regions = $this->totals->groupBy('region_name');

                foreach ($regions as $regionName => $rows) {

                    $startRow = $rowStart;

                    $distinctGroups = $rows->groupBy('distinct_name');

                    // Merge REGION only if there are multiple rows
                    $rowCount = 0;
                    foreach ($distinctGroups as $distinctRows) {
                        $rowCount += count($distinctRows); // data rows
                        $rowCount += ($distinctGroups->count() > 1) ? 1 : 0; // distinct subtotal only if more than 1 distinct
                    }

                    if ($rowCount > 1) {
                        $sheet->mergeCells("A{$startRow}:A" . ($startRow + $rowCount - 1));
                        $sheet->mergeCells("B{$startRow}:B" . ($startRow + $rowCount - 1));
                        $sheet->mergeCells("J{$startRow}:J" . ($startRow + $rowCount - 1));
                    }

                    $sheet->setCellValue('A' . $startRow, $numberConvert($regionSerial));
                    $sheet->setCellValue('B' . $startRow, $regionName);
                    $sheet->setCellValue('J' . $startRow, $rows[0]['school_organization'] ?? '');

                    foreach ($distinctGroups as $distinctName => $distinctRows) {

                        $distinctStart = $rowStart;
                        $distinctCount = count($distinctRows);

                        if ($distinctCount > 1) {
                            $sheet->mergeCells("C{$distinctStart}:C" . ($distinctStart + $distinctCount - 1));
                        }

                        $sheet->setCellValue("C{$distinctStart}", $distinctName);

                        $townshipGroups = $distinctRows->groupBy('township_name');

                        foreach ($townshipGroups as $townshipName => $townshipRows) {

                            $townshipStart = $rowStart;
                            $townshipCount = count($townshipRows);

                            if ($townshipCount > 1) {
                                $sheet->mergeCells("D{$townshipStart}:D" . ($townshipStart + $townshipCount - 1));
                            }

                            $sheet->setCellValue("D{$townshipStart}", $townshipName);

                            foreach ($townshipRows as $row) {
                                $sheet->setCellValue('E' . $rowStart, $row['camp_name']);
                                $sheet->setCellValue('F' . $rowStart, $numberConvert($row['level1_count']));
                                $sheet->setCellValue('G' . $rowStart, $numberConvert($row['level2_count']));
                                $sheet->setCellValue('H' . $rowStart, $numberConvert($row['level3_count']));
                                $sheet->setCellValue('I' . $rowStart, $numberConvert($row['total']));
                                $sheet->getRowDimension($rowStart)->setRowHeight(20);
                                $rowStart++;
                            }
                        }

                        // ===== DISTINCT SUBTOTAL =====
                        if ($distinctGroups->count() > 1) {
                            $subLevel1 = $distinctRows->sum('level1_count');
                            $subLevel2 = $distinctRows->sum('level2_count');
                            $subLevel3 = $distinctRows->sum('level3_count');

                            $subDistinct = 1;
                            $subTownship = $distinctRows->unique('township_name')->count();
                            $subCamp = $distinctRows->unique(
                                fn($item) =>
                                $item['township_name'] . '-' . $item['camp_name']
                            )->count();

                            $sheet->setCellValue('A' . $rowStart, '');
                            $sheet->setCellValue('B' . $rowStart, '');
                            $sheet->setCellValue('C' . $rowStart, $numberConvert($subDistinct));
                            $sheet->setCellValue('D' . $rowStart, $numberConvert($subTownship));
                            $sheet->setCellValue('E' . $rowStart, $numberConvert($subCamp));
                            $sheet->setCellValue('F' . $rowStart, $numberConvert($subLevel1));
                            $sheet->setCellValue('G' . $rowStart, $numberConvert($subLevel2));
                            $sheet->setCellValue('H' . $rowStart, $numberConvert($subLevel3));
                            $sheet->setCellValue('I' . $rowStart, $numberConvert($subLevel1 + $subLevel2 + $subLevel3));
                            $sheet->setCellValue('J' . $rowStart, '');

                            $sheet->getStyle("A{$rowStart}:J{$rowStart}")->getFont()->setBold(true);
                            $sheet->getStyle("C{$rowStart}:I{$rowStart}")
                                ->getFill()
                                ->setFillType(\PhpOffice\PhpSpreadsheet\Style\Fill::FILL_SOLID)
                                ->getStartColor()->setARGB('FFFFFF99');

                            $sheet->getRowDimension($rowStart)->setRowHeight(22);

                            $rowStart++;
                        }
                    }

                    // ===== REGION TOTAL =====
                    $totalLevel1 = $rows->sum('level1_count');
                    $totalLevel2 = $rows->sum('level2_count');
                    $totalLevel3 = $rows->sum('level3_count');

                    $totalDistinct = $rows->unique('distinct_name')->count();
                    $totaltownship = $rows->unique(
                        fn($item) =>
                        $item['distinct_name'] . '-' . $item['township_name']
                    )->count();
                    $totalcamp = $rows->unique(
                        fn($item) =>
                        $item['distinct_name'] . '-' . $item['township_name'] . '-' . $item['camp_name']
                    )->count();

                    $sheet->setCellValue('A' . $rowStart, '');
                    $sheet->setCellValue('B' . $rowStart, "{$regionName}ချုပ်");
                    $sheet->setCellValue('C' . $rowStart, $numberConvert($totalDistinct));
                    $sheet->setCellValue('D' . $rowStart, $numberConvert($totaltownship));
                    $sheet->setCellValue('E' . $rowStart, $numberConvert($totalcamp));
                    $sheet->setCellValue('F' . $rowStart, $numberConvert($totalLevel1));
                    $sheet->setCellValue('G' . $rowStart, $numberConvert($totalLevel2));
                    $sheet->setCellValue('H' . $rowStart, $numberConvert($totalLevel3));
                    $sheet->setCellValue('I' . $rowStart, $numberConvert($totalLevel1 + $totalLevel2 + $totalLevel3));
                    $sheet->setCellValue('J' . $rowStart, '');

                    $sheet->getStyle("A{$rowStart}:J{$rowStart}")->getFont()->setBold(true);
                    $sheet->getStyle("A{$rowStart}:J{$rowStart}")
                        ->getFill()
                        ->setFillType(\PhpOffice\PhpSpreadsheet\Style\Fill::FILL_SOLID)
                        ->getStartColor()->setARGB('FF92D050');

                    $sheet->getRowDimension($rowStart)->setRowHeight(22);

                    $rowStart++;
                    $regionSerial++;
                }

                $lastRow = $sheet->getHighestRow();
                $sheet->getStyle("A4:J{$lastRow}")
                    ->getBorders()->getAllBorders()
                    ->setBorderStyle(\PhpOffice\PhpSpreadsheet\Style\Border::BORDER_THIN);

                $sheet->getStyle("A1:J{$lastRow}")
                    ->getAlignment()
                    ->setHorizontal(\PhpOffice\PhpSpreadsheet\Style\Alignment::HORIZONTAL_CENTER)
                    ->setVertical(\PhpOffice\PhpSpreadsheet\Style\Alignment::VERTICAL_CENTER);
            }
        ];
    }
}
