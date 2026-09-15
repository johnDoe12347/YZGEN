<?php

namespace App\Exports;

use Maatwebsite\Excel\Concerns\FromArray;
use Maatwebsite\Excel\Concerns\WithMapping;
use Maatwebsite\Excel\Concerns\WithEvents;
use Maatwebsite\Excel\Events\AfterSheet;

class ReportCampExcel implements FromArray, WithMapping, WithEvents
{
    protected $schools;
    protected $session_year;
    protected $from_date;
    protected $to_date;

    public function __construct($schools, $session_year , $from_date, $to_date)
    {
        $this->schools = $schools;
         $this->from_date = $from_date;
        $this->to_date = $to_date;
        $this->session_year = $session_year;
    }

    public function array(): array
    {
        return $this->schools->toArray();
    }

    public function map($school): array
    {
        return [
            $school['school_name'] ?? '',
            $school['school_organization'] ?? '',
            $school['regionState']['region_state_name'] ?? '',
            $school['distinct']['distinct_name'] ?? '',
            $school['township']['township_name'] ?? '',
        ];
    }

    public function registerEvents(): array
    {
        return [
            AfterSheet::class => function(AfterSheet $event) {

                $sheet = $event->sheet->getDelegate();
                $sheet->mergeCells('A1:F1');
                $sheet->setCellValue('A1', 'ပညာရေးဝန်ကြီးဌာန');
                $sheet->getStyle('A1')->getFont()->setBold(true)->setSize(14);

                $sheet->mergeCells('A2:F2');
                $sheet->setCellValue('A2', $this->session_year . ' ပညာသင်နှစ်၊ ကျောင်းပြင်ပ အလယ်တန်းပညာရေး(NFPEMS)');
                $sheet->getStyle('A2')->getFont()->setBold(true)->setSize(12);

                $sheet->mergeCells('A3:F3');
                $sheet->setCellValue('A3', '(' . $this->from_date . ' မှ ' . $this->to_date .  ') စာသင်စခန်းစာရင်း');
                $sheet->getStyle('A3')->getFont()->setBold(true)->setSize(12);
                $headings = [
                    'စဉ်',
                    'စခန်းအမည်',
                    'ဌာနအမည် / အဖွဲ့အစည်း',
                    'တိုင်းဒေသကြီး / ပြည်နယ်',
                    'ခရိုင်',
                    'မြို့နယ်',
                ];

                $col = 'A';
                foreach ($headings as $heading) {
                    $sheet->setCellValue($col . '4', $heading);
                    $col++;
                }

                $sheet->getStyle('A4:F4')->getFont()->setBold(true);

                $columnWidths = [
                    'A' => 6,'B' => 35,'C' => 28,'D' => 28, 'E' =>30,'F' => 15, 
                ];

                foreach ($columnWidths as $col => $width) {
                    $sheet->getColumnDimension($col)->setWidth($width);
                }
                $rowStart = 5;

                foreach ($this->schools as $index => $school) {

                    $col = 'A';
                    $sheet->setCellValue($col . $rowStart,
                            app()->getLocale() == 'mm' 
                                ? \App\Helpers\NumberHelper::ConvertNoEngToMm($index + 1) 
                                : ($index + 1)
                    );

                    $sheet->getStyle($col . $rowStart)
                        ->getAlignment()
                        ->setHorizontal(\PhpOffice\PhpSpreadsheet\Style\Alignment::HORIZONTAL_CENTER);

                    $col++;

                    $data = $this->map($school);

                    foreach ($data as $value) {
                        $sheet->setCellValue($col . $rowStart, $value);
                        $col++;
                    }

                    $rowStart++;
                }

                $lastRow = $sheet->getHighestRow();

                for ($i = 1; $i <= $lastRow; $i++) {
                    $sheet->getRowDimension($i)->setRowHeight(20);
                }
                $lastColumn = $sheet->getHighestColumn();

                $sheet->getStyle("A4:{$lastColumn}{$lastRow}")
                    ->getBorders()
                    ->getAllBorders()
                    ->setBorderStyle(\PhpOffice\PhpSpreadsheet\Style\Border::BORDER_THIN);
                $sheet->getStyle("A1:{$lastColumn}{$lastRow}")
                    ->getAlignment()
                    ->setHorizontal(\PhpOffice\PhpSpreadsheet\Style\Alignment::HORIZONTAL_CENTER)
                    ->setVertical(\PhpOffice\PhpSpreadsheet\Style\Alignment::VERTICAL_CENTER);
            },
        ];
    }
}