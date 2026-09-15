<?php
namespace App\Exports;

use Maatwebsite\Excel\Concerns\FromArray;
use Maatwebsite\Excel\Concerns\WithMapping;
use Maatwebsite\Excel\Concerns\WithEvents;
use Maatwebsite\Excel\Events\AfterSheet;
use Carbon\Carbon;

class ReportexportExcel implements FromArray, WithMapping, WithEvents
{
    protected $students;
    protected $session_year;
    protected $from_date;
    protected $to_date;

    public function __construct($students, $session_year, $from_date, $to_date)
    {
        $this->students = $students;
        $this->session_year = $session_year;
        $this->from_date = $from_date;
        $this->to_date = $to_date;
    }

    public function array(): array
    {
        return $this->students->toArray();
    }

   public function map($student): array
    {
        $dob = isset($student['dob']) ? Carbon::parse($student['dob']) : Carbon::now();
        $today = Carbon::now();

        $years = $today->year - $dob->year;
        $months = $today->month - $dob->month;
        if ($months < 0) {
            $years--;
            $months += 12;
        }
        $ageDisplay = "{$years}နှစ် {$months}လ";

        return [
            $student['student_name'] ?? '',
            $student['level'] ?? '',
            $student['gender'] ?? '',
            $student['parentInfo']['father_name'] ?? '',
            $student['parentInfo']['mother_name'] ?? '',
            $dob->format('d-m-Y'),
            $ageDisplay,
            $student['schoolInfo']['school_name'] ?? '',
            $student['township']['township_name'] ?? '',
            $student['distinct']['distinct_name'] ?? '',
            $student['schoolInfo']['regionState']['region_state_name'] ?? '',
            $student['schoolInfo']['school_organization'] ?? '',
            $student['created_at'],
        ];
    }

    public function registerEvents(): array
    {
        return [
            AfterSheet::class => function(AfterSheet $event) {
                $sheet = $event->sheet->getDelegate();
                $sheet->mergeCells('A1:N1');
                $sheet->setCellValue('A1', 'ပညာရေးဝန်ကြီးဌာန');
                $sheet->getStyle('A1')->getFont()->setBold(true)->setSize(14);

                $sheet->mergeCells('A2:N2');
                $sheet->setCellValue('A2', $this->session_year . ' ပညာသင်နှစ်၊  ကျောင်းပြင်ပအလယ်တန်းပညာရေး (NFPEMS)');
                $sheet->getStyle('A2')->getFont()->setBold(true)->setSize(12);
                $sheet->mergeCells('A3:N3');
                $sheet->setCellValue('A3', '(' . $this->from_date . ' မှ ' . $this->to_date .  ') ကျောင်းသားစာရင်း');
                $sheet->getStyle('A3')->getFont()->setBold(true)->setSize(12);
                 $headings = [
                    'စဉ်', 'အမည်', 'Level', 'ကျား/မ/ကိုရင်/သီလရှင်',
                    'အဘအမည်', 'အမိအမည်', 'မွေးသက္ကရာဇ်', 'အသက်',
                    'စာသင်စခန်းအမည်', 'မြို့နယ်', 'ခရိုင်', 'တိုင်း/ပြည်နယ်', 'ဌာန/အဖွဲ့အစည်း','စတင်ထည့်သွင်းခဲ့ချိန်'
                ];
                $headings = [
                    'စဉ်', 'အမည်', 'Level', 'ကျား/မ/ကိုရင်/သီလရှင်',
                    'အဘအမည်', 'အမိအမည်', 'မွေးသက္ကရာဇ်', 'အသက်',
                    'စာသင်စခန်းအမည်', 'မြို့နယ်', 'ခရိုင်', 'တိုင်း/ပြည်နယ်', 'ဌာန/အဖွဲ့အစည်း','စတင်ထည့်သွင်းခဲ့ချိန်'
                ];

                $col = 'A';
                foreach ($headings as $heading) {
                    $sheet->setCellValue($col . '4', $heading);
                    $col++;
                }
                $sheet->getStyle('A4:N4')->getFont()->setBold(true);
                $columnWidths = [
                    'A' => 6,   'B' => 20,  'C' => 10,  'D' => 20,
                    'E' => 20,  'F' => 20,  'G' => 12,  'H' => 10,
                    'I' => 25,  'J' => 15,  'K' => 15,  'L' => 15,  'M' => 25, 'N' => 20,
                ];
                foreach ($columnWidths as $col => $width) {
                    $sheet->getColumnDimension($col)->setWidth($width);
                }

                $rowStart =5;
                foreach ($this->students as $index => $student) {
                    $col = 'A';
                    $sheet->setCellValue($col . $rowStart,
                            app()->getLocale() == 'mm' 
                                ? \App\Helpers\NumberHelper::ConvertNoEngToMm($index + 1) 
                                : ($index + 1)
                    );
                    $sheet->getStyle($col . $rowStart)->getAlignment()->setHorizontal(\PhpOffice\PhpSpreadsheet\Style\Alignment::HORIZONTAL_CENTER);
                    $col++;
                    $data = $this->map($student);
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